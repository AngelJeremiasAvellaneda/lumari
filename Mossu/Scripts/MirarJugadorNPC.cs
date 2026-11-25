
using UnityEngine;

public class MirarJugadorNPC : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public SistemaDialogo sistemaDialogo;
    public Animator animatorNPC;

    [Header("Configuracion")]
    public float velocidadGiro = 5f;

    [Range(-180f, 180f)]
    public float correccionAngulo = 0f;

    public bool regresarAlTerminar = true;

    private Quaternion rotacionInicial;

    void Start()
    {
        rotacionInicial = transform.rotation;

        if (animatorNPC == null)
            animatorNPC = GetComponentInChildren<Animator>();
    }

    void LateUpdate()
    {
        if (jugador == null ||
            sistemaDialogo == null ||
            animatorNPC == null)
            return;

        bool conversando =
            sistemaDialogo.AnimatorActivo == animatorNPC;

        Quaternion objetivo = rotacionInicial;

        if (conversando)
        {
            Vector3 direccion =
                jugador.position - transform.position;

            direccion.y = 0f;

            if (direccion.sqrMagnitude > 0.001f)
            {
                objetivo =
                    Quaternion.LookRotation(direccion) *
                    Quaternion.Euler(0f, correccionAngulo, 0f);
            }
            else
            {
                return;
            }
        }
        else if (!regresarAlTerminar)
        {
            return;
        }

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            objetivo,
            velocidadGiro * 90f * Time.deltaTime
        );
    }
}
