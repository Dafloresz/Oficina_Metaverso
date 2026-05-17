# Metaverso Oficina — Unity 6 + Meta XR SDK

Projeto de experiência VR desenvolvido em Unity 6 utilizando o Meta XR SDK. O ambiente simula uma oficina mecânica interativa onde o usuário pode explorar o espaço, interagir com painéis, abrir portões e manipular objetos físicos com as mãos.

---

## 📌 Sobre o Projeto
Metaverso Oficina é um projeto de experiência VR desenvolvido em Unity 6 com o Meta XR SDK, simulando uma oficina mecânica interativa. 
O usuário pode explorar o ambiente, interagir com um painel que exibe o nome da oficina e abre o portão ao se aproximar, além de pegar e manipular objetos físicos como uma chave de boca que emite som ao cair no chão.

## Tecnologias utilizadas

- **Unity 6** (6000.3.13f1)
- **Meta XR All-in-One SDK**
- **Unity OpenXR Meta**
- **Meta XR Simulator**
- **Meta XR Building Blocks:** Camera Rig, Controller Tracking, Interactions Rig (OVRInteractionComprehensive)

---

## Scripts

### 1. PainelOficina.cs


Exibe um painel interativo com o nome da oficina e um botão de ação quando o usuário se aproxima do estabelecimento, criando uma experiência de UI contextual no mundo VR.

**Como foi criado:**
Utiliza um `Sphere Collider` com `Is Trigger` ativado no objeto `PainelOficina` para definir uma zona de proximidade. Quando o Camera Rig do usuário entra nessa zona, os elementos de UI (nome e botão) são ativados. Ao sair da zona, os elementos são desativados novamente.

**Como foi implementado:**
- Adicionado ao objeto `PainelOficina` na cena
- O `CanvasPainel` está configurado em modo **World Space** com escala `0.005` para aparecer no mundo 3D
- O `Sphere Collider` tem raio `3` (metros) e `Is Trigger` marcado
- Os objetos `NomeOficina` e `BotaoAbrir` começam **desativados** no Inspector e são ativados/desativados pelo script
- O `CanvasPainel` possui os componentes `Graphic Raycaster` e `Tracked Device Raycaster` para permitir interação via ray do controller

```csharp
using UnityEngine;

public class PainelOficina : MonoBehaviour
{
    [Header("Arraste os objetos aqui no Inspector")]
    public GameObject nomeOficina;
    public GameObject botaoAbrir;

    private void OnTriggerEnter(Collider other)
    {
        if (nomeOficina != null) nomeOficina.SetActive(true);
        if (botaoAbrir != null)  botaoAbrir.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (nomeOficina != null) nomeOficina.SetActive(false);
        if (botaoAbrir != null)  botaoAbrir.SetActive(false);
    }
}
```

---

### 2. PortaoController.cs

Cria uma animação de abertura do portão da oficina ao pressionar o botão no painel, movendo-o suavemente da posição fechada (Y = 7) para a posição aberta (Y = 19).

**Como foi criado:**
Utiliza uma `Coroutine` com `Vector3.MoveTowards` para mover o portão de forma suave e contínua entre duas posições no eixo Y. A função `AbrirPortao()` é pública para poder ser chamada diretamente pelo evento `On Click ()` do componente `Button` do Unity.

**Como foi implementado:**
- Adicionado ao objeto do **Portão** na cena
- O campo `Portao` recebe o Transform do objeto do portão
- Os valores `yFechado = 7` e `yAberto = 19` correspondem às posições reais do portão na cena
- O botão `BotaoAbrir` no Canvas tem o evento `On Click ()` configurado para chamar `PortaoController → AbrirPortao()`
- Uma flag `estaAbrindo` evita que a animação seja chamada várias vezes simultaneamente

```csharp
using UnityEngine;
using System.Collections;

public class PortaoController : MonoBehaviour
{
    [Header("Arraste o Portão aqui")]
    public Transform portao;

    [Header("Posições Y")]
    public float yFechado = 7f;
    public float yAberto  = 19f;
    public float velocidade = 3f;

    private bool estaAbrindo = false;

    public void AbrirPortao()
    {
        if (!estaAbrindo)
            StartCoroutine(MoverPortao());
    }

    private IEnumerator MoverPortao()
    {
        estaAbrindo = true;

        Vector3 destino = portao.position;
        destino.y = yAberto;

        while (Vector3.Distance(portao.position, destino) > 0.01f)
        {
            portao.position = Vector3.MoveTowards(
                portao.position,
                destino,
                velocidade * Time.deltaTime
            );
            yield return null;
        }

        portao.position = destino;
        estaAbrindo = false;
    }
}
```

---

### 3. SomQueda.cs

Reproduz um som de impacto metálico sempre que a chave de boca (objeto físico interativo da cena) colidir com qualquer superfície, aumentando o realismo da física do ambiente.

**Como foi criado:**
Utiliza o evento `OnCollisionEnter` do Unity, que é chamado automaticamente pela engine sempre que o objeto com `Rigidbody` colide com outro `Collider`. O som é reproduzido via `AudioSource` acoplado ao mesmo objeto.

**Como foi implementado:**
- Adicionado ao objeto `Chave15` na cena
- A `Chave15` já possui o componente `ISDK_HandGrabInteraction` do Meta XR SDK para ser pegada com as mãos
- Um componente `Audio Source` foi adicionado à `Chave15` com `Play On Awake` desmarcado
- O campo `AudioClip` do `Audio Source` recebe um arquivo `.wav` de som de metal importado no projeto
- O campo `Audio Source` do script recebe o componente `Audio Source` da própria `Chave15`
- Qualquer colisão, independente de força, dispara o som

```csharp
using UnityEngine;

public class SomQueda : MonoBehaviour
{
    public AudioSource audioSource;

    private void OnCollisionEnter(Collision collision)
    {
        audioSource.Play();
    }
}
```

---

## Como rodar o projeto

1. Clone o repositório
2. Abra no **Unity 6** (versão 6000.3.13f1)
3. Instale o **Meta XR All-in-One SDK** via Unity Asset Store
4. Instale o **Meta XR Simulator** na sua máquina
5. Abra a cena `Oficina` em `Assets/Scenes/`
6. Ative o **Meta XR Simulator** (ícone do Meta na barra de tarefas)
7. Clique em **Play** no Unity

---

## Observações

- O Canvas do painel está em modo **World Space** — necessário para aparecer no ambiente 3D do VR
- O componente `Tracked Device Raycaster` no Canvas é essencial para o ray do controller conseguir clicar nos botões
- O `Sphere Collider` de proximidade usa `Is Trigger = true` para não criar colisão física com o personagem
- Os objetos de UI começam desativados no Inspector antes do Play

## 👨‍💻 Autor

Desenvolvido por *Thiago Figueiredo Piazentin*
* Github: Dafloresz
* Linkedin: https://www.linkedin.com/in/thiagopiazentin/

## 📄 Licença
Este projeto está sob a licença MIT.
Sinta-se livre para estudar, modificar e utilizar como base para outros projetos.
