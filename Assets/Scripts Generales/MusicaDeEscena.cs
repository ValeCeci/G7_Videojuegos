using UnityEngine;

// Poner en cualquier objeto de una escena para indicar que musica debe sonar en ella.
// Si no existe un GestorMusica todavia (p.ej. al probar el nivel directamente en el editor),
// se crea uno automaticamente.
public class MusicaDeEscena : MonoBehaviour
{
    [SerializeField] private AudioClip musica;
    [SerializeField] private float duracionFundido = 1.5f;

    private void Start()
    {
        if (GestorMusica.Instancia == null)
            new GameObject("GestorMusica", typeof(GestorMusica));

        GestorMusica.Instancia.Reproducir(musica, duracionFundido);
    }
}
