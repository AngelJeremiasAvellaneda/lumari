
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SonidoDialogoNPC : MonoBehaviour
{
    [Header("Sonidos de voz")]
    public AudioClip[] sonidos;

    [Header("Configuración")]
    [Range(0f, 1f)]
    public float volumen = 0.35f;

    [Range(0.5f, 2f)]
    public float tonoMinimo = 0.9f;

    [Range(0.5f, 2f)]
    public float tonoMaximo = 1.1f;

    [Min(1)]
    public int reproducirCadaNLetras = 3;

    private AudioSource audioSource;
    private int contadorLetras;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void ReiniciarContador()
    {
        contadorLetras = 0;
        DetenerSonido();
    }

    public void ReproducirLetra(char letra)
    {
        if (sonidos == null || sonidos.Length == 0)
            return;

        if (!char.IsLetterOrDigit(letra))
            return;

        contadorLetras++;

        if (contadorLetras %
            Mathf.Max(1, reproducirCadaNLetras) != 0)
            return;

        AudioClip clip =
            sonidos[Random.Range(0, sonidos.Length)];

        if (clip == null)
            return;

        // Detener el sonido anterior para evitar
        // que se acumulen varias voces.
        audioSource.Stop();

        audioSource.pitch = Random.Range(
            Mathf.Min(tonoMinimo, tonoMaximo),
            Mathf.Max(tonoMinimo, tonoMaximo)
        );

        audioSource.clip = clip;
        audioSource.volume = volumen;
        audioSource.Play();
    }

    public void DetenerSonido()
    {
        if (audioSource != null)
            audioSource.Stop();
    }
}
