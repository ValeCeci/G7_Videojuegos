using UnityEngine;
using UnityEngine.SceneManagement;

// Punto de control: al tocarlo se enciende y guarda donde reaparece el jugador.
// GameOver recarga la escena al reiniciar; la posicion se guarda en variables estaticas,
// que sobreviven a esa recarga, asi el jugador aparece aqui y no al inicio del nivel.
// Si se carga otra escena (siguiente nivel o menu principal) el checkpoint guardado se borra.
public class Checkpoint : MonoBehaviour
{
    private static string escenaGuardada;
    private static Vector3 posicionGuardada;

    [Tooltip("Donde aparece el jugador, relativo al checkpoint (circulo verde en la escena)")]
    [SerializeField] private Vector2 puntoReaparicion = new Vector2(0f, 0.4f);
    [SerializeField] private AudioClip sonidoActivar;

    private static readonly int HashActivo = Animator.StringToHash("activo");
    private Animator animator;

    private Vector3 PosicionReaparicion => transform.position + (Vector3)puntoReaparicion;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // Al recargar el nivel, el checkpoint que estaba activo vuelve a verse encendido
        if (escenaGuardada == gameObject.scene.name && posicionGuardada == PosicionReaparicion)
            animator.SetBool(HashActivo, true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || animator.GetBool(HashActivo)) return;

        escenaGuardada = gameObject.scene.name;
        posicionGuardada = PosicionReaparicion;

        // Solo queda encendido el ultimo que se toco
        foreach (var checkpoint in FindObjectsByType<Checkpoint>(FindObjectsSortMode.None))
            checkpoint.animator.SetBool(HashActivo, checkpoint == this);

        GestorSonidos.Reproducir(sonidoActivar);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Registrar()
    {
        escenaGuardada = null;
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    // Se ejecuta despues del Awake de los objetos de la escena y antes de su Start
    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (escena.name != escenaGuardada)
        {
            escenaGuardada = null;
            return;
        }

        var jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
            jugador.transform.position = posicionGuardada;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(PosicionReaparicion, 0.25f);
    }
}
