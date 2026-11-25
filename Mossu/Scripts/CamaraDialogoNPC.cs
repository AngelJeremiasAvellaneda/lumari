
using UnityEngine;

public class CamaraDialogoNPC : MonoBehaviour
{
    [Header("Referencias")]
    public Transform puntoCamara;
    public Transform objetivoMirada;
    public SistemaDialogo sistemaDialogo;

    [Header("Movimiento")]
    [Min(0.1f)]
    public float velocidadMovimiento = 3f;

    [Min(0.1f)]
    public float velocidadRotacion = 5f;

    [Header("Opciones")]
    public bool activarCamaraDialogo = true;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    private bool conversacionAnterior;

    void Start()
    {
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    void LateUpdate()
    {
        if (!activarCamaraDialogo ||
            sistemaDialogo == null ||
            puntoCamara == null)
            return;

        bool conversando = sistemaDialogo.EstaHablando;

        Vector3 posicionObjetivo = posicionInicial;
        Quaternion rotacionObjetivo = rotacionInicial;

        if (conversando)
        {
            posicionObjetivo = puntoCamara.position;

            if (objetivoMirada != null)
            {
                Vector3 direccion =
                    objetivoMirada.position -
                    posicionObjetivo;

                if (direccion.sqrMagnitude > 0.001f)
                {
                    rotacionObjetivo =
                        Quaternion.LookRotation(direccion);
                }
            }
            else
            {
                rotacionObjetivo = puntoCamara.rotation;
            }
        }

        float pasoMovimiento =
            1f - Mathf.Exp(
                -velocidadMovimiento * Time.deltaTime
            );

        float pasoRotacion =
            1f - Mathf.Exp(
                -velocidadRotacion * Time.deltaTime
            );

        transform.position = Vector3.Lerp(
            transform.position,
            posicionObjetivo,
            pasoMovimiento
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotacionObjetivo,
            pasoRotacion
        );

        conversacionAnterior = conversando;
    }
}
