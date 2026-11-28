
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

    public bool Conversando =>
        sistemaDialogo != null &&
        sistemaDialogo.EstaHablando &&
        sistemaDialogo.PropietarioActual == this;

    void Start()
    {
        MostrarIndicador(false);
    }

    void Update()
    {
        if (sistemaDialogo == null)
            return;

        if (conversacionPropia && !Conversando)
            conversacionPropia = false;

        bool jugadorCerca = collidersJugador.Count > 0;

        MostrarIndicador(
            jugadorCerca && !sistemaDialogo.EstaHablando
        );

        if (!jugadorCerca)
            return;

        if (!Input.GetKeyDown(teclaInteraccion))
            return;

        // El propietario actual es el único que puede avanzar.
        if (Conversando)
        {
            sistemaDialogo.SiguienteFrase(this);
            return;
        }

        // No permitir que otro NPC inicie mientras hay conversación.
        if (sistemaDialogo.EstaHablando)
            return;

        if (dialogos == null || dialogos.Length == 0)
        {
            Debug.LogWarning(
                nombreNPC + " no tiene diálogos asignados."
            );
            return;
        }

        sistemaDialogo.IniciarDialogo(
            this,
            nombreNPC,
            dialogos,
            animatorNPC,
            estadoReaccion,
            estadoSalto
        );

        conversacionPropia = Conversando;

        MostrarIndicador(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (EsJugador(other))
            collidersJugador.Add(other);
    }

    void OnTriggerExit(Collider other)
    {
        if (!EsJugador(other))
            return;
        collidersJugador.Remove(other);

        if (collidersJugador.Count == 0)
        {
            if (Conversando)
                sistemaDialogo.TerminarDialogo(this);

            conversacionPropia = false;
            MostrarIndicador(false);
        }
    }

    bool EsJugador(Collider other)
    {
        return other.CompareTag("Player") ||
            (other.attachedRigidbody != null &&
             other.attachedRigidbody.CompareTag("Player"));
    }

    void MostrarIndicador(bool mostrar)
    {
        if (indicadorInteraccion != null &&
            indicadorInteraccion.activeSelf != mostrar)
        {
            indicadorInteraccion.SetActive(mostrar);
        }
    }
}
