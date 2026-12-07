using System.Collections;
using UnityEngine;

public class BolaBarroController : Enemigo
{
    private static readonly int CaminandoHash = Animator.StringToHash("caminando");
    private static readonly int PrepararAtaqueHash = Animator.StringToHash("prepararAtaque");
    private static readonly int AtaqueHash = Animator.StringToHash("atacar");
    private static readonly int RecibioDanioHash = Animator.StringToHash("recibioDanio");
    private static readonly int MuerteHash = Animator.StringToHash("muerte");

    [Header("Bola de Barro")]
    public float SegundosHastaDesaparecer = 1.5f;
    public float MultiplicadorVelocidadDash = 2f;

    void Start()
    {
        base.Awake();
    }

    // FixedUpdate porque todo el movimiento es por fisica (Rigidbody2D)
    private void FixedUpdate()
    {
        if (EstadoActual == EstadosEnemigo.Muerto) return;

        // Durante la preparacion y el dash manda la corrutina de ataque.
        // CambioEstado pone la velocidad a cero cuando el jugador esta cerca y frenaria el dash.
        if (EstaAtacando) return;

        CambioEstado();
        switch (EstadoActual)
        {
            case EstadosEnemigo.Atacando:
                if (Time.time >= ProximoAtaque)
                    StartCoroutine(Atacar());
                else
                    Detenerse();
                break;
            case EstadosEnemigo.Caminando:
                ControlarMovimiento();
                break;
            case EstadosEnemigo.Idle:
                Detenerse();
                break;
            // RecibiendoDanio: se queda quieta hasta que termine la invulnerabilidad
        }
    }

    protected override void ControlarMovimiento()
    {
        float dirX = Mathf.Sign(Jugador.position.x - transform.position.x);
        Orientar(dirX);
        Rb.velocity = new Vector2(dirX * Velocidad, Rb.velocity.y);
        EstaCaminando = true;
        Animator.SetBool(CaminandoHash, true);
    }

    private void Detenerse()
    {
        Rb.velocity = new Vector2(0f, Rb.velocity.y);
        EstaCaminando = false;
        Animator.SetBool(CaminandoHash, false);
    }

    protected override IEnumerator Atacar()
    {
        EstaAtacando = true;
        Detenerse();

        // Mirar al jugador y fijar la direccion del dash una sola vez
        float dirX = Mathf.Sign(Jugador.position.x - transform.position.x);
        Orientar(dirX);

        // Preparacion (telegrafia el ataque)
        Animator.SetTrigger(PrepararAtaqueHash);
        yield return new WaitForSeconds(TiempoPreparacionDash);

        // Dash
        var zonaDeDanio = ZonaDanio.GetComponent<BoxCollider2D>();
        zonaDeDanio.enabled = true;
        Animator.SetBool(AtaqueHash, true);
        GestorSonidos.Reproducir(SonidoAtaque);

        float tiempo = 0f;
        while (tiempo < DuracionDash)
        {
            Rb.velocity = new Vector2(dirX * Velocidad * MultiplicadorVelocidadDash, Rb.velocity.y);
            tiempo += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        zonaDeDanio.enabled = false;
        Animator.SetBool(AtaqueHash, false);
        Rb.velocity = new Vector2(0f, Rb.velocity.y);

        // El cooldown ya no bloquea la corrutina: FixedUpdate lo comprueba con ProximoAtaque
        ProximoAtaque = Time.time + CooldownAtaque;
        EstaAtacando = false;
    }

    // Ojo: esta corrutina la arranca ZonaDanioPlayer (en el jugador), no la bola,
    // por eso el StopAllCoroutines de Morir() no la detiene y hay que comprobar el estado.
    public override IEnumerator RecibirDanio(int danio)
    {
        // Invulnerable mientras prepara o ejecuta el dash, y durante la invulnerabilidad tras un golpe
        if (EstaAtacando
            || EstadoActual == EstadosEnemigo.RecibiendoDanio
            || EstadoActual == EstadosEnemigo.Muerto)
            yield break;

        EstadoActual = EstadosEnemigo.RecibiendoDanio;
        Vida -= danio;
        GestorSonidos.Reproducir(SonidoRecibirDanio);
        if (Vida <= 0)
        {
            Morir();
            yield break;
        }

        Detenerse();
        Animator.SetTrigger(RecibioDanioHash);
        yield return new WaitForSeconds(SegundosInvulnerabilidad);

        if (EstadoActual != EstadosEnemigo.Muerto)
            EstadoActual = EstadosEnemigo.Idle;
    }

    protected override void Morir()
    {
        EstadoActual = EstadosEnemigo.Muerto;
        EstaAtacando = false;
        StopAllCoroutines();
        ZonaDanio.GetComponent<BoxCollider2D>().enabled = false;
        foreach (var col in GetComponents<Collider2D>())
            col.enabled = false;
        Rb.velocity = Vector2.zero;
        Rb.simulated = false;
        Animator.SetBool(CaminandoHash, false);
        Animator.SetBool(AtaqueHash, false);
        Animator.SetTrigger(MuerteHash);
        GestorSonidos.Reproducir(SonidoMuerte);
        Destroy(gameObject, SegundosHastaDesaparecer);
    }
}
