using UnityEngine;

/// <summary>
/// ATIRADOR GENÉRICO
/// Coloque este script em qualquer objeto que precise atirar:
/// o jogador (atira com uma tecla) ou um inimigo (atira sozinho).
/// Funciona junto com o script "Projetil" que fica no prefab do tiro.
/// </summary>
public class Atirador : MonoBehaviour
{
    // ------------------------------------------------------------
    // 1) COMO O TIRO É DISPARADO
    // ------------------------------------------------------------
    public enum ModoDeDisparo
    {
        Manual,     // atira quando o jogador aperta uma tecla
        Automatico  // atira sozinho, de tempos em tempos (bom para inimigos)
    }

    // ------------------------------------------------------------
    // 2) PARA ONDE O TIRO VAI
    // ------------------------------------------------------------
    public enum DirecaoDoTiro
    {
        Cima,
        Baixo,
        Esquerda,
        Direita,
        MirarNoAlvo // o tiro vai na direção do alvo (ex.: inimigo mirando no jogador)
    }

    [Header("Modo de disparo")]
    public ModoDeDisparo modo = ModoDeDisparo.Manual;

    [Tooltip("Tecla usada para atirar (só vale no modo Manual)")]
    public KeyCode teclaDeTiro = KeyCode.Space;

    [Header("Tiro")]
    [Tooltip("Arraste aqui o prefab do tiro (ele precisa ter o script Projetil)")]
    public GameObject prefabDoTiro;

    [Tooltip("De onde o tiro sai. Se deixar vazio, sai do centro deste objeto")]
    public Transform pontoDeDisparo;

    [Tooltip("Tempo (em segundos) entre um tiro e outro")]
    public float intervaloEntreTiros = 0.5f;

    [Header("Direção")]
    public DirecaoDoTiro direcao = DirecaoDoTiro.Direita;

    [Tooltip("Quem o tiro deve acertar. Use a TAG do alvo (ex.: Inimigo ou Player)")]
    public string tagDoAlvo = "Inimigo";

    [Tooltip("Só para MirarNoAlvo: arraste o alvo aqui. " +
             "Se deixar vazio, o script procura sozinho um objeto com a tag acima")]
    public Transform alvo;

    [Header("Tiro múltiplo (opcional)")]
    [Tooltip("Quantos tiros saem de uma vez (1 = tiro normal, 3 = tiro triplo...)")]
    public int quantidadeDeTiros = 1;

    [Tooltip("Abertura do leque, em graus (só vale se tiver mais de 1 tiro)")]
    public float anguloDeEspalhamento = 30f;

    // ------------------------------------------------------------
    // VARIÁVEIS INTERNAS
    // ------------------------------------------------------------
    private float proximoTiro; // guarda o momento em que já pode atirar de novo

    void Start()
    {
        // Se for para mirar e ninguém definiu o alvo, tenta achar pela tag
        if (direcao == DirecaoDoTiro.MirarNoAlvo && alvo == null)
        {
            ProcurarAlvo();
        }
    }

    void Update()
    {
        // Ainda não passou o tempo de espera? Então não faz nada
        if (Time.time < proximoTiro) return;

        bool deveAtirar = false;

        if (modo == ModoDeDisparo.Manual)
        {
            // GetKey = true enquanto a tecla estiver pressionada
            // (segurar a tecla = metralhadora, respeitando o intervalo)
            deveAtirar = Input.GetKey(teclaDeTiro);
        }
        else // Automatico
        {
            deveAtirar = true;
        }

        if (deveAtirar)
        {
            Atirar();
            proximoTiro = Time.time + intervaloEntreTiros; // marca quando poderá atirar de novo
        }
    }

    // Cria o(s) tiro(s) no jogo
    void Atirar()
    {
        if (prefabDoTiro == null)
        {
            Debug.LogWarning("Atirador: falta arrastar o Prefab Do Tiro no Inspector!");
            return;
        }

        // Onde o tiro nasce
        Vector3 origem = (pontoDeDisparo != null) ? pontoDeDisparo.position : transform.position;

        // Descobre a direção base e transforma em um ângulo (em graus)
        Vector2 direcaoBase = CalcularDirecao();
        float anguloBase = Mathf.Atan2(direcaoBase.y, direcaoBase.x) * Mathf.Rad2Deg;

        // Cria cada tiro (se for só 1, o laço roda uma vez só)
        for (int i = 0; i < quantidadeDeTiros; i++)
        {
            // Calcula o desvio de cada tiro para formar o leque
            float desvio = 0f;
            if (quantidadeDeTiros > 1)
            {
                float posicaoNoLeque = i / (float)(quantidadeDeTiros - 1); // vai de 0 até 1
                desvio = Mathf.Lerp(-anguloDeEspalhamento / 2f, anguloDeEspalhamento / 2f, posicaoNoLeque);
            }

            // Converte o ângulo final de volta para uma direção (x, y)
            float angulo = (anguloBase + desvio) * Mathf.Deg2Rad;
            Vector2 direcaoFinal = new Vector2(Mathf.Cos(angulo), Mathf.Sin(angulo));

            // Instantiate = cria uma cópia do prefab na cena
            GameObject tiro = Instantiate(prefabDoTiro, origem, Quaternion.identity);

            // Avisa o tiro para onde ir e quem acertar
            Projetil projetil = tiro.GetComponent<Projetil>();
            if (projetil != null)
            {
                projetil.Configurar(direcaoFinal, tagDoAlvo);
            }
            else
            {
                Debug.LogWarning("Atirador: o prefab do tiro precisa ter o script Projetil!");
            }
        }
    }

    // Devolve a direção (x, y) para onde o tiro deve ir
    Vector2 CalcularDirecao()
    {
        switch (direcao)
        {
            case DirecaoDoTiro.Cima:     return Vector2.up;
            case DirecaoDoTiro.Baixo:    return Vector2.down;
            case DirecaoDoTiro.Esquerda: return Vector2.left;
            case DirecaoDoTiro.Direita:  return Vector2.right;

            case DirecaoDoTiro.MirarNoAlvo:
                if (alvo == null) ProcurarAlvo(); // tenta de novo (o alvo pode ter nascido depois)
                if (alvo != null)
                {
                    // (destino - origem) dá a direção; normalized deixa o tamanho igual a 1
                    return ((Vector2)alvo.position - (Vector2)transform.position).normalized;
                }
                return Vector2.down; // se não achou alvo, atira para baixo
        }

        return Vector2.right;
    }

    // Procura um objeto na cena que tenha a tag do alvo
    void ProcurarAlvo()
    {
        try
        {
            GameObject encontrado = GameObject.FindGameObjectWithTag(tagDoAlvo);
            if (encontrado != null) alvo = encontrado.transform;
        }
        catch (UnityException)
        {
            // Acontece quando a tag não foi criada em Edit > Project Settings > Tags and Layers
            Debug.LogWarning("Atirador: a tag \"" + tagDoAlvo + "\" não existe. Crie ela no Unity!");
        }
    }
}
