using UnityEngine;

/// <summary>
/// PROJÉTIL (O TIRO)
/// Coloque este script no PREFAB do tiro.
/// Ele anda em linha reta, causa dano ao alvo e some depois de um tempo.
/// Quem define a direção e o alvo é o script "Atirador".
/// </summary>
public class Projetil : MonoBehaviour
{
    [Header("Configurações do tiro")]
    [Tooltip("Velocidade do tiro")]
    public float velocidade = 10f;

    [Tooltip("Dano que o tiro causa ao acertar o alvo")]
    public float dano = 1f;

    [Tooltip("Depois de quantos segundos o tiro some sozinho (evita encher a cena de tiros)")]
    public float tempoDeVida = 3f;

    [Tooltip("Marque se o sprite do tiro está desenhado apontando para a DIREITA e você quer que ele gire")]
    public bool girarParaDirecao = false;

    // Esses valores são enviados pelo Atirador
    private Vector2 direcaoDoTiro = Vector2.right;
    private string tagDoAlvo = "";

    // O Atirador chama esta função logo depois de criar o tiro
    public void Configurar(Vector2 direcao, string tagAlvo)
    {
        direcaoDoTiro = direcao.normalized; // normalized = tamanho 1 (só a direção importa)
        tagDoAlvo = tagAlvo;

        // Gira o sprite para "olhar" para onde está indo (opcional)
        if (girarParaDirecao)
        {
            float angulo = Mathf.Atan2(direcaoDoTiro.y, direcaoDoTiro.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        }
    }

    void Start()
    {
        // Destroy com tempo = apaga este objeto depois de X segundos
        Destroy(gameObject, tempoDeVida);
    }

    void Update()
    {
        // Anda sempre na mesma direção. Time.deltaTime deixa igual em qualquer computador
        transform.position += (Vector3)(direcaoDoTiro * velocidade * Time.deltaTime);
    }

    // Roda quando o tiro encosta em outro objeto (o Collider do tiro precisa estar com "Is Trigger" marcado)
    void OnTriggerEnter2D(Collider2D outro)
    {
        // Se tem uma tag definida, só acerta quem tiver essa tag
        // (assim o tiro do inimigo não acerta outros inimigos, por exemplo)
        if (!string.IsNullOrEmpty(tagDoAlvo) && !outro.CompareTag(tagDoAlvo))
        {
            return;
        }

        // Avisa o alvo que levou dano: procura uma função chamada "ReceberDano" nos scripts dele
        // (DontRequireReceiver = não dá erro se o alvo não tiver essa função)
        outro.SendMessage("ReceberDano", dano, SendMessageOptions.DontRequireReceiver);

        // O tiro some depois de acertar
        Destroy(gameObject);
    }
}
