
using UnityEngine;

public class MovimientoPlayer : MonoBehaviour
{
    public float velocidad = 4f;

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 movimiento = new Vector3(
            horizontal,
            0f,
            vertical
        ).normalized;

        transform.Translate(
            movimiento * velocidad * Time.deltaTime,
            Space.World
        );
    }
}
