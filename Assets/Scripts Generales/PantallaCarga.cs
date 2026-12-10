using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Pantalla de carga global: se crea sola desde Resources/PantallaCarga la primera vez que se usa
// y sobrevive entre escenas. Uso desde cualquier script:
//     PantallaCarga.Cargar("IslaTierra");
//     PantallaCarga.Cargar(indiceBuild);
public class PantallaCarga : MonoBehaviour
{
    public static PantallaCarga Instancia { get; private set; }

    // Mientras sea true los demas scripts pueden ignorar input (igual que MenuPausa.JuegoPausado)
    public static bool Cargando { get; private set; }

    [Header("Referencias")]
    [SerializeField] private CanvasGroup grupo;
    [SerializeField] private Image animacion;

    [Header("Animacion (frames de Cargando.aseprite)")]
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPorSegundo = 10f;

    [Header("Tiempos")]
    [SerializeField] private float duracionFundido = 0.3f;
    [Tooltip("Tiempo minimo visible, para que no parpadee en cargas muy rapidas")]
    [SerializeField] private float tiempoMinimo = 1f;

    private const string RutaPrefab = "PantallaCarga";

    public static void Cargar(string escena)
    {
        if (!Application.CanStreamedLevelBeLoaded(escena))
        {
            Debug.LogError($"PantallaCarga: la escena '{escena}' no esta en Build Settings");
            return;
        }
        ObtenerInstancia()?.Iniciar(() => SceneManager.LoadSceneAsync(escena));
    }

    public static void Cargar(int indiceBuild)
    {
        ObtenerInstancia()?.Iniciar(() => SceneManager.LoadSceneAsync(indiceBuild));
    }

    private static PantallaCarga ObtenerInstancia()
    {
        if (Instancia != null) return Instancia;

        var prefab = Resources.Load<PantallaCarga>(RutaPrefab);
        if (prefab == null)
        {
            Debug.LogError($"PantallaCarga: falta el prefab Resources/{RutaPrefab}");
            return null;
        }
        return Instantiate(prefab); // Awake asigna Instancia
    }

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
        Mostrar(false);
    }

    private void Iniciar(System.Func<AsyncOperation> empezarCarga)
    {
        if (Cargando) return; // Evita dobles cargas (p. ej. dos clics seguidos)
        StartCoroutine(RutinaCarga(empezarCarga));
    }

    private IEnumerator RutinaCarga(System.Func<AsyncOperation> empezarCarga)
    {
        Cargando = true;
        Mostrar(true);
        yield return Fundir(0f, 1f);

        // Varias pantallas (GameOver, Win, Pausa) dejan el tiempo en 0
        Time.timeScale = 1f;

        AsyncOperation op = empezarCarga();
        op.allowSceneActivation = false;

        float transcurrido = 0f;
        while (!ListaParaActivar(op, transcurrido))
        {
            transcurrido += Time.unscaledDeltaTime;
            yield return null;
        }

        op.allowSceneActivation = true;
        yield return new WaitUntil(() => op.isDone);

        yield return Fundir(1f, 0f);
        Mostrar(false);
        Cargando = false;
    }

    // Decide cuando se puede cambiar a la escena nueva.
    // op.progress llega como maximo a 0.9 mientras allowSceneActivation sea false.
    private bool ListaParaActivar(AsyncOperation op, float transcurrido)
    {
        bool escenaCargada = op.progress >= 0.9f;
        bool tiempoCumplido = transcurrido >= tiempoMinimo;
        return escenaCargada && tiempoCumplido;
    }

    private void Update()
    {
        if (!Cargando || frames == null || frames.Length == 0) return;

        // unscaledTime: la animacion sigue aunque timeScale sea 0
        int frame = (int)(Time.unscaledTime * framesPorSegundo) % frames.Length;
        animacion.sprite = frames[frame];
    }

    private IEnumerator Fundir(float desde, float hasta)
    {
        for (float t = 0f; t < duracionFundido; t += Time.unscaledDeltaTime)
        {
            grupo.alpha = Mathf.Lerp(desde, hasta, t / duracionFundido);
            yield return null;
        }
        grupo.alpha = hasta;
    }

    private void Mostrar(bool visible)
    {
        // No se desactiva el objeto: eso detendria la corrutina. Se oculta con alpha
        if (!visible) grupo.alpha = 0f;
        grupo.blocksRaycasts = visible; // Bloquea clics en los botones de abajo mientras carga
    }
}
