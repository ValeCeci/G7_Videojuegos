using UnityEngine;

// Gestor de efectos de sonido (SFX). Los sonidos suenan desde aqui y no desde el objeto que
// los provoca, asi no se cortan si ese objeto se destruye (balas, golpes del jefe, enemigos muertos).
// Uso desde cualquier script:  GestorSonidos.Reproducir(clip);
public class GestorSonidos : MonoBehaviour
{
    private static GestorSonidos _instancia;

    [Header("Configuracion")]
    [Range(0f, 1f)]
    [SerializeField] private float volumenEfectos = 1f;

    [Tooltip("Cuantos sonidos pueden sonar a la vez")]
    [SerializeField] private int tamanoPool = 12;

    [Tooltip("Variacion aleatoria de tono para que un mismo sonido repetido no suene identico")]
    [Range(0f, 0.3f)]
    [SerializeField] private float variacionTono = 0.08f;

    // Clave de PlayerPrefs: el volumen elegido en Opciones se conserva entre escenas y sesiones
    private const string ClaveVolumen = "VolumenEfectos";

    private AudioSource[] _fuentes;
    private int _siguienteFuente;

    private static GestorSonidos Instancia
    {
        get
        {
            // Se crea solo la primera vez que alguien pide un sonido: no hace falta ponerlo en la escena
            if (_instancia == null)
                new GameObject("GestorSonidos", typeof(GestorSonidos));
            return _instancia;
        }
    }

    private void Awake()
    {
        if (_instancia != null && _instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        _instancia = this;
        DontDestroyOnLoad(gameObject);
        volumenEfectos = PlayerPrefs.GetFloat(ClaveVolumen, volumenEfectos);

        _fuentes = new AudioSource[tamanoPool];
        for (int i = 0; i < tamanoPool; i++)
        {
            _fuentes[i] = gameObject.AddComponent<AudioSource>();
            _fuentes[i].playOnAwake = false;
            // A diferencia de la musica, los efectos SI respetan AudioListener.pause:
            // al abrir MenuPausa se congelan solos y continuan al reanudar
            _fuentes[i].ignoreListenerPause = false;
        }
    }

    // ---------- API publica (estatica para llamarla sin referencias) ----------

    public static void Reproducir(AudioClip clip, float volumen = 1f)
    {
        if (clip == null) return;
        Instancia.ReproducirInterno(clip, volumen, true);
    }

    // Para sonidos de UI o que deben sonar siempre igual (sin variacion de tono)
    public static void ReproducirSinVariacion(AudioClip clip, float volumen = 1f)
    {
        if (clip == null) return;
        Instancia.ReproducirInterno(clip, volumen, false);
    }

    // Elige un clip al azar de la lista (p.ej. 3 sonidos distintos de golpe)
    public static void ReproducirAleatorio(AudioClip[] clips, float volumen = 1f)
    {
        if (clips == null || clips.Length == 0) return;
        Reproducir(clips[Random.Range(0, clips.Length)], volumen);
    }

    public static float Volumen => Instancia.volumenEfectos;

    public static void CambiarVolumen(float nuevoVolumen)
    {
        Instancia.volumenEfectos = Mathf.Clamp01(nuevoVolumen);
        PlayerPrefs.SetFloat(ClaveVolumen, Instancia.volumenEfectos);
    }

    // ---------- Interno ----------

    private void ReproducirInterno(AudioClip clip, float volumen, bool variarTono)
    {
        AudioSource fuente = ObtenerFuenteLibre();
        fuente.clip = clip;
        fuente.volume = volumen * volumenEfectos;
        fuente.pitch = variarTono ? 1f + Random.Range(-variacionTono, variacionTono) : 1f;
        fuente.Play();
    }

    private AudioSource ObtenerFuenteLibre()
    {
        // Busca una fuente que no este sonando, empezando por la siguiente en turno
        for (int i = 0; i < _fuentes.Length; i++)
        {
            int indice = (_siguienteFuente + i) % _fuentes.Length;
            if (!_fuentes[indice].isPlaying)
            {
                _siguienteFuente = (indice + 1) % _fuentes.Length;
                return _fuentes[indice];
            }
        }

        // Todas ocupadas: se reutiliza la que toca por turno (corta el sonido mas antiguo)
        AudioSource robada = _fuentes[_siguienteFuente];
        _siguienteFuente = (_siguienteFuente + 1) % _fuentes.Length;
        return robada;
    }
}
