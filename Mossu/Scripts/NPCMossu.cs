
using UnityEngine;

public class NPCMossu : MonoBehaviour
{
    [Header("Configuración")]
    public string nombreNPC = "Mossu";
    public SistemaDialogo sistemaDialogo;
    public Animator animatorNPC;
    public GameObject indicadorInteraccion;

    [Header("Diálogos configurables")]
    public DialogoNPC[] dialogos;

    private bool jugadorCerca;

    void Start()
    {
        if (indicadorInteraccion != null)
            indicadorInteraccion.SetActive(false);
    }

    void Update()
    {
        if (!jugadorCerca || sistemaDialogo == null)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!sistemaDialogo.EstaHablando)
            {
                sistemaDialogo.IniciarDialogo(
                    nombreNPC,
                    dialogos,
                    animatorNPC
                );
            }
            else
            {
                sistemaDialogo.SiguienteFrase();
            }
        }

        // Mostrar indicador solo cuando no hay diálogo.
        if (indicadorInteraccion != null)
        {
            indicadorInteraccion.SetActive(
                !sistemaDialogo.EstaHablando
            );
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;

            if (indicadorInteraccion != null)
                indicadorInteraccion.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;

            if (indicadorInteraccion != null)
                indicadorInteraccion.SetActive(false);

            if (sistemaDialogo != null &&
                sistemaDialogo.EstaHablando)
            {
                sistemaDialogo.TerminarDialogo();
            }
        }
    }
}
