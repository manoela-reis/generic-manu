# 🎮 Scripts genéricos para minigames 2D na Unity

Este pacote tem **3 scripts em C#** para usar em minigames 2D simples:

| Script | Para que serve |
|---|---|
| `MovimentoGenerico.cs` | Move um objeto (esquerda/direita, cima/baixo, livre ou estilo Flappy Bird) |
| `Atirador.cs` | Faz um objeto atirar (jogador com tecla, inimigo automático) |
| `Projetil.cs` | É o tiro: anda, causa dano e some |

O README tem **duas partes**:

- 👉 **Parte 1:** versão mega resumida (2 minutos)
- 👉 **Parte 2:** versão completa, explicadinha, com solução de problemas e desafios

---

# ⚡ PARTE 1: Versão mega resumida

### Movimento
1. Arraste `MovimentoGenerico` para o personagem.
2. No Inspector, escolha o **Tipo**: `Horizontal`, `Vertical`, `Livre` ou `Flappy`.
3. Ajuste a **Velocidade**. Pronto! Ele já não sai da tela.

### Tiro
1. Crie um objeto de tiro (sprite + `Projetil` + `Collider2D` com **Is Trigger** + `Rigidbody2D` **Kinematic**) e transforme em **Prefab**.
2. Arraste `Atirador` para quem vai atirar e coloque o prefab em **Prefab Do Tiro**.
3. Escolha o **Modo** (`Manual` = tecla, `Automatico` = sozinho), a **Direção** e a **Tag Do Alvo**.
   - Jogador: Manual, tag do alvo = `Inimigo`
   - Inimigo: Automático, tag do alvo = `Player`
4. Crie a tag `Inimigo` em *Edit > Project Settings > Tags and Layers* e aplique nos inimigos (o jogador usa a tag `Player` que já existe).

### Dano
Quem pode levar tiro precisa ter esta função:

```csharp
public float vida = 3f;

void ReceberDano(float dano)
{
    vida -= dano;
    if (vida <= 0) Destroy(gameObject);
}
```

✅ Se algo não funcionar, vá direto para a seção **"Problemas comuns"** na Parte 2.

---

# 📘 PARTE 2: Versão completa

## 1. Antes de começar

- Projeto **2D** (ou 3D usando só o plano X/Y; os scripts mexem em X e Y).
- Coloque os 3 arquivos `.cs` dentro da pasta **Assets** (de preferência em `Assets/Scripts`).
- Os nomes dos arquivos **não podem ser mudados** (o nome do arquivo precisa ser igual ao nome da classe dentro dele).
- A câmera da cena precisa ser **ortográfica** (padrão do 2D) e ter a tag **MainCamera** (padrão da Main Camera).
- Os scripts usam o sistema de input clássico (`Input.GetAxisRaw`). Se aparecer um erro dizendo `InvalidOperationException` sobre Input, vá em **Edit > Project Settings > Player > Other Settings > Active Input Handling** e escolha **Both** (ou *Input Manager (Old)*).

---

## 2. MovimentoGenerico

### 2.1 Como aplicar

1. Selecione o personagem na aba **Hierarchy**.
2. Arraste o script `MovimentoGenerico` para o **Inspector** (ou use *Add Component*).
3. Configure as opções (veja a tabela abaixo).
4. Aperte **Play** e teste.

> ⚠️ O script move o objeto pelo `transform`. Se o personagem tiver um `Rigidbody2D` com **Gravity Scale** diferente de 0, a gravidade da Unity vai brigar com o movimento. Para este script, **remova o Rigidbody2D** ou deixe o Gravity Scale em **0**.

### 2.2 Opções do Inspector

| Opção | O que faz |
|---|---|
| **Tipo** | Como o objeto se move (veja abaixo) |
| **Velocidade** | Rapidez do movimento (Horizontal, Vertical e Livre) |
| **Gravidade** | (Flappy) força que puxa para baixo |
| **Força Pulo** | (Flappy) impulso para cima ao apertar a tecla |
| **Tecla Pulo** | (Flappy) tecla do pulo (Espaço por padrão) |
| **Limitar Na Tela** | Marcado = o objeto não sai da área do jogo |
| **Usar Camera Como Limite** | Marcado = os limites são calculados pela câmera |
| **Margem** | Distância mínima da borda (use ~metade do tamanho do personagem) |
| **Limite Minimo / Maximo** | Limites manuais (só valem se desmarcar "Usar Camera Como Limite") |

### 2.3 Os 4 tipos de movimento

- **Horizontal:** só anda para os lados (setas ← → ou A/D).
- **Vertical:** só anda para cima e para baixo (setas ↑ ↓ ou W/S).
- **Livre:** anda nas 4 direções, inclusive na diagonal (sem ficar mais rápido na diagonal).
- **Flappy:** o objeto cai sozinho e "pula" ao apertar a tecla de pulo. Quando encosta no chão ou no teto (os limites), a velocidade vertical zera.

### 2.4 Receitas prontas

| Minigame | Configuração |
|---|---|
| Nave que anda de um lado ao outro (tipo Space Invaders) | Tipo = Horizontal, Velocidade = 6 |
| Passarinho estilo Flappy Bird | Tipo = Flappy, Gravidade = 15, Força Pulo = 7 |
| Personagem de jogo de desviar | Tipo = Livre, Velocidade = 5 |
| Elevador / plataforma que sobe e desce com as setas | Tipo = Vertical |

### 2.5 Limites manuais (quando usar)

Se o jogo tem uma **área menor que a tela** (por exemplo, o personagem só pode andar numa quadra), desmarque **Usar Camera Como Limite** e preencha **Limite Minimo** (canto inferior esquerdo) e **Limite Maximo** (canto superior direito). Selecionando o objeto, uma **caixa verde** aparece na aba *Scene* mostrando a área.

---

## 3. Atirador + Projetil

Estes dois scripts **trabalham juntos**:

- `Atirador` decide **quando** e **para onde** atirar.
- `Projetil` cuida do **tiro**: anda, acerta e some.

### 3.1 Passo 1: criar o prefab do tiro

1. Na **Hierarchy**, crie um objeto 2D (por exemplo *2D Object > Sprites > Circle*) e chame de `Tiro`.
2. Diminua o tamanho dele (Scale ex.: 0.3, 0.3, 1).
3. Adicione o script **`Projetil`**.
4. Adicione um **Collider2D** (por exemplo *Circle Collider 2D*) e marque **Is Trigger**.
5. Adicione um **Rigidbody2D** e mude **Body Type** para **Kinematic**.
6. Arraste o objeto da **Hierarchy** para a pasta **Project** (ex.: `Assets/Prefabs`). Isso cria o **prefab**.
7. Apague o objeto `Tiro` da cena (o prefab já está salvo).

#### Opções do `Projetil`

| Opção | O que faz |
|---|---|
| **Velocidade** | Rapidez do tiro |
| **Dano** | Quanto de dano o tiro causa |
| **Tempo De Vida** | Depois de quantos segundos o tiro some sozinho |
| **Girar Para Direcao** | Marque se o sprite está desenhado apontando para a direita e você quer que ele gire conforme a direção |

> 💡 Dica: pode ter prefabs diferentes (tiro rápido, tiro forte, tiro do inimigo) e escolher qual usar em cada `Atirador`.

### 3.2 Passo 2: criar as tags

As **tags** dizem quem pode ser atingido por quem.

1. Clique em qualquer objeto, no Inspector clique em **Tag > Add Tag...**
2. Clique no **+** e crie a tag `Inimigo`.
3. Selecione os inimigos e escolha a tag `Inimigo`.
4. O jogador deve usar a tag **`Player`** (ela já existe na Unity).

### 3.3 Passo 3: configurar o jogador para atirar

No objeto do jogador, adicione o script **`Atirador`** e configure:

| Opção | Valor sugerido |
|---|---|
| Modo | `Manual` |
| Tecla De Tiro | `Space` (ou outra) |
| Prefab Do Tiro | arraste o prefab `Tiro` |
| Ponto De Disparo | (opcional) um objeto filho na ponta da nave |
| Intervalo Entre Tiros | `0.3` |
| Direcao | `Cima` (ou a que o minigame pedir) |
| Tag Do Alvo | `Inimigo` |

> ⚠️ **Conflito de teclas:** se o mesmo objeto usa `MovimentoGenerico` em modo **Flappy** (pulo com Espaço) e também atira com Espaço, os dois acontecem juntos. Troque a **Tecla De Tiro** para outra (ex.: `Z`).

### 3.4 Passo 4: configurar um inimigo para atirar

No objeto do inimigo, adicione o script **`Atirador`** e configure:

| Opção | Valor sugerido |
|---|---|
| Modo | `Automatico` |
| Prefab Do Tiro | arraste um prefab de tiro (pode ser outro, de outra cor) |
| Intervalo Entre Tiros | `1.5` |
| Direcao | `Baixo` ou `Mirar No Alvo` |
| Tag Do Alvo | `Player` |

Com **Mirar No Alvo**, o inimigo procura sozinho o objeto que tem a tag `Player` e atira na direção dele. Se preferir, arraste o jogador no campo **Alvo**.

### 3.5 Opções do `Atirador`

| Opção | O que faz |
|---|---|
| **Modo** | `Manual` (tecla) ou `Automatico` (sozinho, de tempos em tempos) |
| **Tecla De Tiro** | Tecla do tiro (só no modo Manual). Segurar a tecla = tiro contínuo, respeitando o intervalo |
| **Prefab Do Tiro** | O prefab que será criado a cada tiro |
| **Ponto De Disparo** | De onde o tiro sai. Vazio = sai do centro do objeto |
| **Intervalo Entre Tiros** | Segundos entre um tiro e outro |
| **Direcao** | `Cima`, `Baixo`, `Esquerda`, `Direita` ou `Mirar No Alvo` |
| **Tag Do Alvo** | Quem o tiro pode acertar. **Sempre preencha!** |
| **Alvo** | (Mirar No Alvo) quem será mirado. Vazio = procura pela tag |
| **Quantidade De Tiros** | Quantos tiros saem de uma vez (1 = normal, 3 = triplo...) |
| **Angulo De Espalhamento** | Abertura do leque dos tiros, em graus |

### 3.6 Receitas prontas

| Minigame | Configuração |
|---|---|
| Nave que atira para cima | Manual, Direção = Cima, Tag Do Alvo = Inimigo |
| Inimigo que atira para baixo | Automático, Direção = Baixo, Tag Do Alvo = Player |
| Inimigo que persegue com a mira | Automático, Direção = Mirar No Alvo, Tag Do Alvo = Player |
| Tiro triplo (tipo "shotgun") | Quantidade De Tiros = 3, Ângulo De Espalhamento = 30 |
| Metralhadora | Manual, Intervalo Entre Tiros = 0.1 |
| Atirador de lado (tipo Mario) | Manual, Direção = Direita |

---

## 4. Fazendo o alvo receber dano

Quando o tiro acerta alguém com a tag certa, ele procura uma função chamada **`ReceberDano`** nos scripts desse objeto. Se o objeto não tiver essa função, nada acontece (o tiro só some).

Crie um script (por exemplo `Vida.cs`) e coloque no inimigo e/ou no jogador:

```csharp
using UnityEngine;

public class Vida : MonoBehaviour
{
    public float vida = 3f;

    // O nome da função precisa ser EXATAMENTE "ReceberDano"
    void ReceberDano(float dano)
    {
        vida -= dano;                // diminui a vida
        if (vida <= 0)
        {
            Destroy(gameObject);     // morreu: apaga o objeto
        }
    }
}
```

O objeto que pode levar tiro também precisa ter um **Collider2D** (não precisa ser Trigger).

---

## 5. Problemas comuns

| Problema | Provável causa e solução |
|---|---|
| **O personagem não se move** | Confira se o script está ativado (caixinha marcada), se o **Tipo** é o desejado e se o Input está configurado (veja a seção 1). |
| **Erro `InvalidOperationException` de Input** | Mude **Active Input Handling** para **Both** (seção 1). |
| **O personagem cai sozinho ou se comporta estranho** | Há um `Rigidbody2D` com gravidade. Remova ou deixe **Gravity Scale = 0**. |
| **O personagem não respeita a tela** | Confira se a câmera é **ortográfica** e tem a tag **MainCamera**, ou use os limites manuais. |
| **O tiro não aparece** | Falta arrastar o **Prefab Do Tiro** no `Atirador` (veja o aviso amarelo no Console). |
| **O tiro aparece mas parado** | O prefab não tem o script `Projetil` ou a **Velocidade** está em 0. |
| **O tiro atravessa o inimigo** | Confira: o tiro tem **Is Trigger** marcado e um **Rigidbody2D**? O inimigo tem **Collider2D**? A **Tag Do Alvo** é igual à tag do inimigo? |
| **O tiro acerta mas o inimigo não perde vida** | O inimigo não tem a função `ReceberDano` ou o nome está escrito diferente. |
| **Erro "Tag is not defined"** | A tag não foi criada (seção 3.2). Confira também se está escrita igual, incluindo maiúsculas. |
| **O tiro acerta quem atirou** | A **Tag Do Alvo** está vazia. Preencha sempre. |
| **Inimigo atira para o lado errado em "Mirar No Alvo"** | O objeto do jogador não tem a tag `Player`. |
| **O sprite do tiro fica torto** | Se o sprite aponta para a direita, marque **Girar Para Direcao**. Se aponta para outro lado, desmarque. |

---

## 6. Desafios para os alunos 🚀

**Fáceis**
- Mudar a velocidade e o intervalo de tiro até o jogo ficar divertido.
- Criar um tiro rápido e fraco e outro lento e forte (dois prefabs).

**Médios**
- Fazer o inimigo morrer com um efeito (por exemplo, instanciar uma explosão antes do `Destroy`).
- Criar um contador de pontos que aumenta quando um inimigo morre.
- Colocar um som ao atirar (`AudioSource.Play()` dentro da função `Atirar`).

**Difíceis**
- Criar uma barra de vida para o jogador.
- Fazer um item que, ao coletar, ativa o tiro triplo (mudando `quantidadeDeTiros`).
- Criar um chefe com vários `Atirador` ao mesmo tempo, cada um com uma direção diferente.

---

Bom jogo e boas aulas! 🎉
