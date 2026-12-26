
using UnityEngine;
using System.Collections.Generic;

public class NPCInteractivo : MonoBehaviour
{
    [Header("Informacion del NPC")]
    public string nombreNPC = "Nebura";

    [Header("Referencias")]
    public SistemaDialogo sistemaDialogo;
    public Animator animatorNPC;
    public GameObject indicadorInteraccion;

    [Header("Configuracion de animaciones")]
    public string estadoReaccion = "Nebura_Reaccion";
    public string estadoSalto = "Nebura_Elevacion";

    [Header("Dialogos")]
    public DialogoNPC[] dialogos;

    [Header("Interaccion")]
    public KeyCode teclaInteraccion = KeyCode.E;

    private HashSet<Collider> collidersJugador =
        new HashSet<Collider>();

    private bool conversacionPropia;
    private bool interaccionMantenida;

    public bool Conversando =>
        conversacionPropia &&
        sistemaDialogo != null &&
        sistemaDialogo.EstaHablando;

    void Start()
    {
        if (sistemaDialogo == null) sistemaDialogo = FindFirstObjectByType<SistemaDialogo>();
        MostrarIndicador(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f || sistemaDialogo == null)
            return;

        if (!sistemaDialogo.EstaHablando)
            conversacionPropia = false;

        bool jugadorCerca = collidersJugador.Count > 0;

        MostrarIndicador(
            jugadorCerca &&
            !sistemaDialogo.EstaHablando
        );

        bool interaccion = InteraccionPresionada();
        if (!jugadorCerca)
            return;

        if (interaccion)
        {
            if (Conversando)
            {
                sistemaDialogo.SiguienteFrase(this);
            }
            else if (!sistemaDialogo.EstaHablando &&
                     dialogos != null &&
                     dialogos.Length > 0)
            {
                sistemaDialogo.IniciarDialogo(
                    this,
                    nombreNPC,
                    dialogos,
                    animatorNPC,
                    estadoReaccion,
                    estadoSalto
                );

                conversacionPropia =
                    sistemaDialogo.EstaHablando;

                MostrarIndicador(false);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (EsJugador(other))
            collidersJugador.Add(other);
    }

    void OnTriggerExit(Collider other)
    {
        collidersJugador.Remove(other);

        if (collidersJugador.Count == 0)
        {
            if (Conversando)
                sistemaDialogo.TerminarDialogo(this);

            conversacionPropia = false;
            MostrarIndicador(false);
        }
    }

    void OnDisable()
    {
        if (Conversando) sistemaDialogo.TerminarDialogo(this);
        conversacionPropia = false;
        collidersJugador.Clear();
        interaccionMantenida = false;
        MostrarIndicador(false);
    }

    bool InteraccionPresionada()
    {
#if ENABLE_INPUT_SYSTEM
        if (teclaInteraccion == KeyCode.E && UnityEngine.InputSystem.Keyboard.current is { } keyboard)
        {
            bool mantenida = keyboard.eKey.isPressed;
            bool presionada = mantenida && !interaccionMantenida;
            interaccionMantenida = mantenida;
            if (presionada) return true;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(teclaInteraccion);
#else
        return false;
#endif
    }

    bool EsJugador(Collider other)
    {
        return other.CompareTag("Player") ||
            other.GetComponentInParent<StarterAssets.ThirdPersonController>() != null ||
            (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player"));
    }

    void MostrarIndicador(bool mostrar)
    {
        if (indicadorInteraccion == null)
        {
            ForestHud.SetDialoguePrompt(this, mostrar);
            return;
        }
        if (indicadorInteraccion.activeSelf != mostrar)
            indicadorInteraccion.SetActive(mostrar);
    }
}
