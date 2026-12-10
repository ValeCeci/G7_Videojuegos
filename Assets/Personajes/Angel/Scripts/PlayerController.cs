using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Daño")]
    public int Danio = 1;
    public float SegundosInvulnerabilidad = 0.5f;
    public float Rebote = 10f;

    [Tooltip("Tiempo maximo que se bloquea el movimiento tras recibir dano (respaldo si falla el evento de la animacion)")]
    public float SegundosBloqueoDanio = 0.6f;
    public float CooldownAtaque = 1.5f;
    public GameObject ZonaDanio;
    [SerializeField] private int Vida = 5;
    private int VidaMaxima;

    [Header("Sonidos")]
    public AudioClip SonidoRecibirDanio;
    public AudioClip SonidoMuerte;

    [Header("Muerte")]
    [Tooltip("Segundos entre la muerte y la pantalla de Game Over (deja ver la animacion de muerte)")]
    [SerializeField] private float SegundosParaReaparecer = 2.5f;

    private Animator animator;
    private bool PuedeRecibirDanio = true;
    private Rigidbody2D rb;
    private MovimientoJugador movimiento;
    private HUD hud;
    private bool estaAtacando = false;
    private bool estaMuerto = false;
    private Coroutine bloqueoDanio;

    private static readonly int HashAnimRecibirDanio = Animator.StringToHash("recibioDanio");
    private static readonly int HashAtacar = Animator.StringToHash("atacar");
    private static readonly int HashMuerte = Animator.StringToHash("muerte");

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        movimiento = GetComponent<MovimientoJugador>();
        hud = FindObjectOfType<HUD>();
        VidaMaxima = Vida;
        // Las alas recogidas en la partida (en este nivel o en los anteriores) suman dano
        Danio += ProgresoPartida.DanioExtra;
    }

    // Update is called once per frame
    void Update()
    {
        if (MenuPausa.JuegoPausado) return;

        var entradaAtaque = Input.GetMouseButtonDown(0);
        if (entradaAtaque && !estaMuerto) StartCoroutine(Atacar());
        if(Input.GetKeyDown(KeyCode.E))
        {
            Curar();
        }
    }

    public void RecibirDanio(int danio, Vector2 direccion)
    {
        if (PuedeRecibirDanio && !estaMuerto)
        {
            Vida -= danio;
            GestorSonidos.Reproducir(SonidoRecibirDanio);
            hud.ActualizarVidas(Vida);
            if (Vida <= 0)
            {
                Morir();
                return;
            }
            Vector2 rebote = new Vector2(transform.position.x - direccion.x, 1).normalized;
            rb.velocity = Vector2.zero;
            rb.AddForce(rebote * Rebote, ForceMode2D.Impulse);
            animator.SetTrigger(HashAnimRecibirDanio);
            if (bloqueoDanio != null) StopCoroutine(bloqueoDanio);
            bloqueoDanio = StartCoroutine(BloqueoPorDanio());
            StartCoroutine(invulnerabilidad());
        }
    }

    // Muerte instantanea (trampas, aplastamiento...): ignora la vida y la invulnerabilidad
    public void Matar()
    {
        if (estaMuerto) return;
        Vida = 0;
        hud.ActualizarVidas(Vida);
        Morir();
    }

    // El agua mata siempre, ignorando la vida y la invulnerabilidad
    public void MorirPorAgua()
    {
        if (estaMuerto) return;
        Matar();

        // Se hunde despacio en lugar de caer
        rb.velocity = Vector2.zero;
        rb.gravityScale = 0.2f;
    }

    private void Morir()
    {
        estaMuerto = true;
        GestorSonidos.Reproducir(SonidoMuerte);
        StopAllCoroutines();
        ZonaDanio.GetComponent<BoxCollider2D>().enabled = false;

        // Sin control y sin desplazamiento horizontal; la gravedad lo deja caer si muere en el aire
        movimiento.enabled = false;
        rb.velocity = new Vector2(0f, Mathf.Min(rb.velocity.y, 0f));
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

        animator.SetTrigger(HashMuerte);
        StartCoroutine(FinDelJuego());
    }

    // Unico punto que dispara el Game Over, sin importar como murio el jugador (agua, enemigos...).
    // WaitForSeconds usa tiempo escalado: si el jugador pausa durante la animacion de muerte, la espera tambien se pausa.
    private IEnumerator FinDelJuego()
    {
        yield return new WaitForSeconds(SegundosParaReaparecer);

        var gameOver = FindAnyObjectByType<GameOver>();
        if (gameOver != null)
        {
            gameOver.MostrarGameOver();
        }
        else
        {
            // Respaldo para niveles sin pantalla de Game Over: se recarga el nivel
            Debug.LogWarning("No hay GameOver en la escena, se reinicia el nivel");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private IEnumerator Atacar()
    {
        if (!estaAtacando)
        {
            estaAtacando = true;
            animator.SetTrigger(HashAtacar);
            yield return new WaitForSecondsRealtime(CooldownAtaque);
            estaAtacando = false;
        }
    }


    public void ActivarZonaDanio()
    {

        StartCoroutine(ActivarZonaDanioRutina());
    }

    private IEnumerator ActivarZonaDanioRutina()
    {
        var zona = ZonaDanio.GetComponent<BoxCollider2D>();
        zona.enabled = true;
        yield return new WaitForSecondsRealtime(0.05f);
        zona.enabled = false;
    }

    public void BloquearMovimiento()
    {
        movimiento.MovimientoBloqueado = true;
    }

    public void DesbloquearMovimiento()
    {
        if (estaMuerto) return;
        movimiento.MovimientoBloqueado = false;
    }

    // No depende del evento DesbloquearMovimiento de la animacion: si la animacion se interrumpe,
    // el jugador quedaria bloqueado y se deslizaria sin control (sin drag ni friccion)
    private IEnumerator BloqueoPorDanio()
    {
        movimiento.MovimientoBloqueado = true;
        yield return new WaitForSecondsRealtime(SegundosBloqueoDanio);
        bloqueoDanio = null;
        DesbloquearMovimiento();
    }

    private IEnumerator invulnerabilidad()
    {
        PuedeRecibirDanio = false;
        yield return new WaitForSecondsRealtime(SegundosInvulnerabilidad);
        PuedeRecibirDanio = true;
    }

    public void Curar()
    {
        if (estaMuerto) return;
        if(Vida < VidaMaxima && hud.CargasPocion > 0)
        {
            Vida++;
            hud.ActualizarVidas(Vida);
            hud.ActualizarPocion();
        }
    }

}
