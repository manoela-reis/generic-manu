using UnityEngine;

/// <summary>
/// MOVIMENTO GENÉRICO
/// Coloque este script em qualquer objeto (personagem, nave, passarinho...)
/// e escolha no Inspector COMO ele deve se mover.
/// </summary>
public class MovimentoGenerico : MonoBehaviour
{
    // ------------------------------------------------------------
    // 1) TIPOS DE MOVIMENTO DISPONÍVEIS
    // ------------------------------------------------------------
    public enum TipoMovimento
    {
        Horizontal, // só esquerda/direita (setas ← →  ou A/D)
        Vertical,   // só cima/baixo       (setas ↑ ↓  ou W/S)
        Livre,      // as 4 direções ao mesmo tempo
        Flappy      // cai sozinho (gravidade) e "pula" ao apertar uma tecla
    }

    [Header("Tipo de movimento")]
    [Tooltip("Escolha como o objeto vai se mover")]
    public TipoMovimento tipo = TipoMovimento.Horizontal;

    // ------------------------------------------------------------
    // 2) VELOCIDADE (usada em Horizontal, Vertical e Livre)
    // ------------------------------------------------------------
    [Header("Velocidade")]
    [Tooltip("Quanto maior, mais rápido o objeto anda")]
    public float velocidade = 5f;

    // ------------------------------------------------------------
    // 3) CONFIGURAÇÕES DO MODO FLAPPY
    // ------------------------------------------------------------
    [Header("Modo Flappy (só vale se o tipo for Flappy)")]
    [Tooltip("Força que puxa o objeto para baixo")]
    public float gravidade = 15f;

    [Tooltip("Força do pulo ao apertar a tecla")]
    public float forcaPulo = 7f;

    [Tooltip("Tecla usada para pular")]
    public KeyCode teclaPulo = KeyCode.Space;

    // ------------------------------------------------------------
    // 4) LIMITES DA TELA
    // ------------------------------------------------------------
    [Header("Limites da tela")]
    [Tooltip("Marque para o objeto não sair da área do jogo")]
    public bool limitarNaTela = true;

    [Tooltip("Marque para usar o tamanho da câmera como limite automático. " +
             "Desmarque para usar os valores manuais abaixo")]
    public bool usarCameraComoLimite = true;

    [Tooltip("Distância mínima da borda da tela (use mais ou menos o tamanho do personagem / 2)")]
    public float margem = 0.5f;

    [Tooltip("Limite manual: canto inferior esquerdo (X, Y)")]
    public Vector2 limiteMinimo = new Vector2(-8f, -4f);

    [Tooltip("Limite manual: canto superior direito (X, Y)")]
    public Vector2 limiteMaximo = new Vector2(8f, 4f);

    // ------------------------------------------------------------
    // VARIÁVEIS INTERNAS (não aparecem no Inspector)
    // ------------------------------------------------------------
    private float velocidadeVertical; // usada só no modo Flappy
    private Camera cam;               // referência da câmera principal

    // Start roda UMA vez, quando o jogo começa
    void Start()
    {
        cam = Camera.main; // pega a câmera que tem a tag "MainCamera"
    }

    // Update roda a CADA quadro do jogo
    void Update()
    {
        // Lê as teclas: valores vão de -1 a 1
        // Horizontal: seta esquerda = -1, seta direita = +1
        // Vertical:   seta baixo = -1,   seta cima = +1
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // "direcao" guarda para onde (e com que velocidade) vamos andar
        Vector2 direcao = Vector2.zero;

        // Cada tipo de movimento calcula a direção de um jeito diferente
        switch (tipo)
        {
            case TipoMovimento.Horizontal:
                direcao = new Vector2(horizontal * velocidade, 0f);
                break;

            case TipoMovimento.Vertical:
                direcao = new Vector2(0f, vertical * velocidade);
                break;

            case TipoMovimento.Livre:
                direcao = new Vector2(horizontal, vertical).normalized * velocidade;
                // .normalized evita que andar na diagonal seja mais rápido
                break;

            case TipoMovimento.Flappy:
                // A gravidade vai diminuindo a velocidade vertical a cada quadro
                velocidadeVertical -= gravidade * Time.deltaTime;

                // Ao apertar a tecla, o objeto "pula" (velocidade vira para cima)
                if (Input.GetKeyDown(teclaPulo))
                {
                    velocidadeVertical = forcaPulo;
                }

                direcao = new Vector2(0f, velocidadeVertical);
                break;
        }

        // Move o objeto.
        // Time.deltaTime faz a velocidade ser igual em qualquer computador.
        transform.position += (Vector3)(direcao * Time.deltaTime);

        // Depois de mover, impede de sair da tela
        if (limitarNaTela)
        {
            AplicarLimites();
        }
    }

    // Mantém o objeto dentro da área permitida
    void AplicarLimites()
    {
        Vector2 minimo = limiteMinimo;
        Vector2 maximo = limiteMaximo;

        // Se escolheu usar a câmera, calcula os limites automaticamente
        if (usarCameraComoLimite && cam != null && cam.orthographic)
        {
            float metadeAltura = cam.orthographicSize;
            float metadeLargura = metadeAltura * cam.aspect;
            Vector2 centro = cam.transform.position;

            minimo = new Vector2(centro.x - metadeLargura + margem,
                                 centro.y - metadeAltura + margem);
            maximo = new Vector2(centro.x + metadeLargura - margem,
                                 centro.y + metadeAltura - margem);
        }

        Vector3 pos = transform.position;

        // Mathf.Clamp "prende" um número entre um mínimo e um máximo
        float novoX = Mathf.Clamp(pos.x, minimo.x, maximo.x);
        float novoY = Mathf.Clamp(pos.y, minimo.y, maximo.y);

        // No modo Flappy, se bateu no chão ou no teto, zera a velocidade vertical
        // (senão o passarinho "acumula" velocidade encostado na borda)
        if (novoY != pos.y)
        {
            velocidadeVertical = 0f;
        }

        transform.position = new Vector3(novoX, novoY, pos.z);
    }

    // Desenha os limites manuais na aba Scene (só para ajudar a visualizar)
    void OnDrawGizmosSelected()
    {
        if (!limitarNaTela || usarCameraComoLimite) return;

        Gizmos.color = Color.green;
        Vector3 centro = (limiteMinimo + limiteMaximo) / 2f;
        Vector3 tamanho = limiteMaximo - limiteMinimo;
        Gizmos.DrawWireCube(centro, tamanho);
    }
}
