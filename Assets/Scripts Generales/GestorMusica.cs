using System.Collections;
using UnityEngine;

// Gestor de musica global: sobrevive entre escenas y hace fundidos (crossfade) entre pistas.
// Uso desde cualquier script:  GestorMusica.Instancia?.Reproducir(clip);
public class GestorMusica : MonoBehaviour
{
    public static GestorMusica Instancia { get; private set; }

    [Header("Configuracion")]
    [Range(0f, 1f)]
    [SerializeField] private float volumenMusica = 0.7f;
    [SerializeField] private float duracionFundidoPorDefecto = 1.5f;

    [Header("Pausa")]
    [Range(0f, 1f)]
    [SerializeField] private float volumenEnPausa = 0.3f;

    // Dos fuentes: una suena mientras la otra entra/sale, asi el cambio de pista es suave
    private AudioSource _fuenteA;
    private AudioSource _fuenteB;
    private AudioSource _fuenteActiva;
    private Coroutine _fundidoEnCurso;

    // Clave de PlayerPrefs: el volumen elegido en Opciones se conserva entre escenas y sesiones
    private const string ClaveVolumen = "VolumenMusica";

    public float Volumen => volumenMusica;

    // Multiplicador extra que se aplica sobre volumenMusica (lo usa la pausa)
    private float _multiplicadorVolumen = 1f;

    public AudioClip PistaActual => _fuenteActiva != null ? _fuenteActiva.clip : null;

    private void Awake()
    {
        // Singleton: si al recargar una escena aparece otro gestor, se destruye el nuevo
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
        volumenMusica = PlayerPrefs.GetFloat(ClaveVolumen, volumenMusica);

        _fuenteA = CrearFuente();
        _fuenteB = CrearFuente();
        _fuenteActiva = _fuenteA;
    }

    private AudioSource CrearFuente()
    {
        AudioSource fuente = gameObject.AddComponent<AudioSource>();
        fuente.loop = true;
        fuente.playOnAwake = false;
        fuente.volume = 0f;
        // MenuPausa usa AudioListener.pause; la musica lo ignora y gestiona su propia pausa
        fuente.ignoreListenerPause = true;
        return fuente;
    }

    // ---------- API publica ----------

    public void Reproducir(AudioClip clip) => Reproducir(clip, duracionFundidoPorDefecto);

    public void Reproducir(AudioClip clip, float duracionFundido)
    {
        if (clip == null) return;

        // Si ya suena esa pista no se reinicia (evita cortes al volver a la misma escena)
        if (_fuenteActiva.clip == clip && _fuenteActiva.isPlaying) return;

        AudioSource saliente = _fuenteActiva;
        AudioSource entrante = _fuenteActiva == _fuenteA ? _fuenteB : _fuenteA;

        entrante.clip = clip;
        entrante.volume = 0f;
        entrante.Play();
        _fuenteActiva = entrante;

        IniciarFundido(entrante, saliente, duracionFundido);
    }

    public void Detener() => Detener(duracionFundidoPorDefecto);

    public void Detener(float duracionFundido)
    {
        IniciarFundido(null, _fuenteActiva, duracionFundido);
    }

    public void CambiarVolumen(float nuevoVolumen)
    {
        volumenMusica = Mathf.Clamp01(nuevoVolumen);
        PlayerPrefs.SetFloat(ClaveVolumen, volumenMusica);
        if (_fundidoEnCurso == null)
            _fuenteActiva.volume = VolumenObjetivo;
    }

    // La llama MenuPausa al pausar / reanudar
    public void AplicarPausa(bool pausado)
    {
        // TODO(human): decidir como se comporta la musica durante la pausa
    }

    // ---------- Interno ----------

    private float VolumenObjetivo => volumenMusica * _multiplicadorVolumen;

    private void IniciarFundido(AudioSource entrante, AudioSource saliente, float duracion)
    {
        if (_fundidoEnCurso != null)
        {
            StopCoroutine(_fundidoEnCurso);
            // Al detener a mitad de un cambio de pista, la otra fuente podia seguir sonando
            if (entrante == null)
            {
                AudioSource otra = saliente == _fuenteA ? _fuenteB : _fuenteA;
                otra.Stop();
                otra.volume = 0f;
            }
        }
        _fundidoEnCurso = StartCoroutine(Fundido(entrante, saliente, duracion));
    }

    private IEnumerator Fundido(AudioSource entrante, AudioSource saliente, float duracion)
    {
        float volumenInicialSaliente = saliente != null ? saliente.volume : 0f;
        float volumenInicialEntrante = entrante != null ? entrante.volume : 0f;
        float t = 0f;

        while (t < duracion)
        {
            // unscaledDeltaTime: el fundido funciona aunque Time.timeScale sea 0 (pausa)
            t += Time.unscaledDeltaTime;
            float progreso = Mathf.Clamp01(t / duracion);

            if (entrante != null) entrante.volume = Mathf.Lerp(volumenInicialEntrante, VolumenObjetivo, progreso);
            if (saliente != null) saliente.volume = Mathf.Lerp(volumenInicialSaliente, 0f, progreso);
            yield return null;
        }

        if (entrante != null) entrante.volume = VolumenObjetivo;
        if (saliente != null) { saliente.volume = 0f; saliente.Stop(); }
        _fundidoEnCurso = null;
    }
}
