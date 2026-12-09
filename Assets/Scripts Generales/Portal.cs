using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Al entrar, el portal absorbe al jugador y carga el siguiente nivel.
// Si "escenaDestino" esta vacio se usa la siguiente escena de Build Settings;
// si ya no hay mas niveles, se muestra la pantalla de victoria (Win).
public class Portal : MonoBehaviour
{
    [Tooltip("Nombre de la escena a cargar. Vacio = siguiente escena de Build Settings")]
    [SerializeField] private string escenaDestino = "";
    [SerializeField] private float duracionEntrada = 1f;
    [SerializeField] private AudioClip sonidoEntrar;

    [Tooltip("Centro del remolino, relativo al portal")]
    [SerializeField] private Vector2 centro = new Vector2(0f, 0.9f);

    private bool usado;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (usado || !collision.CompareTag("Player")) return;
        usado = true;
        StartCoroutine(Entrar(collision.transform));
    }

    private IEnumerator Entrar(Transform jugador)
    {
        GestorSonidos.Reproducir(sonidoEntrar);

        // Sin control ni fisica mientras entra, asi tampoco puede recibir dano
        var movimiento = jugador.GetComponent<MovimientoJugador>();
        if (movimiento != null) movimiento.enabled = false;
        var rb = jugador.GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = false;

        Vector3 inicio = jugador.position;
        Vector3 escala = jugador.localScale;
        Vector3 destino = transform.position + (Vector3)centro;

        // Time.deltaTime: si se pausa el juego a mitad de la entrada, la animacion tambien se pausa
        for (float t = 0f; t < duracionEntrada; t += Time.deltaTime)
        {
            float progreso = t / duracionEntrada;
            jugador.position = Vector3.Lerp(inicio, destino, progreso);
            jugador.localScale = escala * (1f - progreso);
            jugador.Rotate(0f, 0f, 360f * Time.deltaTime);
            yield return null;
        }
        jugador.localScale = Vector3.zero;

        CargarDestino();
    }

    private void CargarDestino()
    {
        if (!string.IsNullOrEmpty(escenaDestino))
        {
            if (Application.CanStreamedLevelBeLoaded(escenaDestino))
                SceneManager.LoadScene(escenaDestino);
            else
                Debug.LogError($"Portal: la escena '{escenaDestino}' no esta en Build Settings");
            return;
        }

        int siguiente = SceneManager.GetActiveScene().buildIndex + 1;
        if (siguiente < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguiente);
            return;
        }

        // Ultimo nivel: pantalla de victoria
        var win = FindAnyObjectByType<Win>();
        if (win != null)
            win.MostrarWin();
        else
            Debug.LogWarning("Portal: no hay siguiente nivel ni pantalla Win en la escena");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position + (Vector3)centro, 0.2f);
    }
}
