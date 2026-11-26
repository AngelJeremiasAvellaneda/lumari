
using System.Collections;
using UnityEngine;
using TMPro;

public class SistemaDialogo : MonoBehaviour
{
    public Animator AnimatorActivo =>
    EstaHablando ? animatorNPC : null;

    [Header("Interfaz")]
    public GameObject panelDialogo;
    public TMP_Text nombreNPC;
    public TMP_Text textoDialogo;

    [Header("Texto progresivo")]
    [Min(0f)]
    public float tiempoEntreLetras = 0.04f;

    [Header("Animaciones")]
    public bool esperarAnimaciones = true;

    [Header("Audio")]
    public SonidoDialogoNPC sonidoNPC;

    private DialogoNPC[] frases;
    private int indice;
    private Animator animatorNPC;

    private Coroutine rutinaTexto;
    private Coroutine rutinaAnimacion;

    private bool escribiendo;
    private bool animacionEnCurso;

    public bool EstaHablando { get; private set; }

    private string nombreEstadoReaccion;
    private string nombreEstadoSalto;
    void Start()
    {
        panelDialogo.SetActive(false);
    }

    
    public void IniciarDialogo(
        string nombre,
        DialogoNPC[] dialogos,
        Animator animator,
        string estadoReaccion = "Mossu_Reaccion_Mejorado",
        string estadoSalto = "Mossu_Salto_Vertical")
    {
        if (EstaHablando ||
            dialogos == null ||
            dialogos.Length == 0)
            return;

        frases = dialogos;
        indice = 0;
        animatorNPC = animator;

        // NUEVO: Obtener el sonido del NPC actual.
        sonidoNPC = animatorNPC != null
            ? animatorNPC.GetComponent<SonidoDialogoNPC>()
            : null;

        // Comprobar si encontramos el componente.
        if (sonidoNPC != null)
        {
            Debug.Log("Sonido encontrado: " + nombre);
        }
        else
        {
            Debug.LogWarning("No se encontro sonido: " + nombre);
        }

        nombreEstadoReaccion = estadoReaccion;
        nombreEstadoSalto = estadoSalto;

        EstaHablando = true;

        nombreNPC.text = nombre;
        panelDialogo.SetActive(true);

        MostrarFrase();
    }


    void MostrarFrase()
    {
        DetenerRutinas();

        DialogoNPC frase = frases[indice];

        textoDialogo.text = frase.texto ?? "";
        textoDialogo.maxVisibleCharacters = 0;

        if (sonidoNPC != null)
            sonidoNPC.ReiniciarContador();

        escribiendo = true;
        rutinaTexto = StartCoroutine(EscribirTexto());

        if (animatorNPC == null)
            return;

        animatorNPC.ResetTrigger("Reaccionar");
        animatorNPC.ResetTrigger("Saltar");

        switch (frase.animacion)
        {
            case AnimacionNPC.Idle:
                animatorNPC.SetBool("EstaHablando", false);
                break;

            case AnimacionNPC.Hablar:
                animatorNPC.SetBool("EstaHablando", true);
                break;

            case AnimacionNPC.Reaccion:
                animatorNPC.SetBool("EstaHablando", false);
                animatorNPC.SetTrigger("Reaccionar");

                if (esperarAnimaciones)
                {
                    rutinaAnimacion = StartCoroutine(
                        EsperarAnimacion(nombreEstadoReaccion)
                    );
                }
                break;

            case AnimacionNPC.Salto:
                animatorNPC.SetBool("EstaHablando", false);
                animatorNPC.SetTrigger("Saltar");

                if (esperarAnimaciones)
                {
                    rutinaAnimacion = StartCoroutine(
                    EsperarAnimacion(nombreEstadoSalto)
                );
                }
                break;
        }
    }

    
    IEnumerator EscribirTexto()
    {
        textoDialogo.ForceMeshUpdate();

        int cantidad =
            textoDialogo.textInfo.characterCount;

        for (int i = 0; i < cantidad; i++)
        {
            textoDialogo.maxVisibleCharacters = i + 1;

            if (sonidoNPC != null)
            {
                char letra =
                    textoDialogo.textInfo.characterInfo[i]
                        .character;

                sonidoNPC.ReproducirLetra(letra);
            }

            yield return new WaitForSeconds(
                tiempoEntreLetras
            );
        }

        // Terminó de aparecer la frase.
        escribiendo = false;
        rutinaTexto = null;

        // Detener inmediatamente la voz.
        if (sonidoNPC != null)
            sonidoNPC.DetenerSonido();
    }


    IEnumerator EsperarAnimacion(string estado)
    {
        animacionEnCurso = true;

        if (animatorNPC == null)
        {
            animacionEnCurso = false;
            yield break;
        }

        int hashEstado = Animator.StringToHash(estado);
        float tiempoEspera = 0f;

        while (EstaHablando &&
               animatorNPC != null &&
               animatorNPC.GetCurrentAnimatorStateInfo(0)
                   .shortNameHash != hashEstado)
        {
            tiempoEspera += Time.deltaTime;

            if (tiempoEspera > 2f)
            {
                Debug.LogWarning(
                    "No se encontró el estado: " + estado
                );

                animacionEnCurso = false;
                rutinaAnimacion = null;
                yield break;
            }

            yield return null;
        }

        while (EstaHablando && animatorNPC != null)
        {
            AnimatorStateInfo info =
                animatorNPC.GetCurrentAnimatorStateInfo(0);

            if (info.shortNameHash != hashEstado ||
                info.normalizedTime >= 1f)
                break;

            yield return null;
        }

        animacionEnCurso = false;
        rutinaAnimacion = null;
    }

    public void SiguienteFrase()
    {
        if (!EstaHablando)
            return;

        if (escribiendo)
        {
            if (rutinaTexto != null)
                StopCoroutine(rutinaTexto);

            textoDialogo.maxVisibleCharacters =
                int.MaxValue;

            escribiendo = false;
            rutinaTexto = null;

            if (sonidoNPC != null)
                sonidoNPC.DetenerSonido();

            return;
        }

        if (animacionEnCurso)
            return;

        indice++;

        if (indice >= frases.Length)
        {
            TerminarDialogo();
            return;
        }

        MostrarFrase();
    }

    void DetenerRutinas()
    {
        if (rutinaTexto != null)
        {
            StopCoroutine(rutinaTexto);
            rutinaTexto = null;
        }

        if (rutinaAnimacion != null)
        {
            StopCoroutine(rutinaAnimacion);
            rutinaAnimacion = null;
        }

        escribiendo = false;
        animacionEnCurso = false;

        if (sonidoNPC != null)
            sonidoNPC.DetenerSonido();
    }

    public void TerminarDialogo()
    {
        if (!EstaHablando)
            return;

        EstaHablando = false;

        DetenerRutinas();
        panelDialogo.SetActive(false);

        if (animatorNPC != null)
        {
            animatorNPC.SetBool("EstaHablando", false);
            animatorNPC.ResetTrigger("Reaccionar");
            animatorNPC.ResetTrigger("Saltar");
        }

        animatorNPC = null;
    }
}
