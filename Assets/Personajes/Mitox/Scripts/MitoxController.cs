using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MitoxController : Jefe
{

    private static readonly int _hashCargandoAtaque = Animator.StringToHash("cargandoAtaque");
    private static readonly int _hashRecibirDanio = Animator.StringToHash("recibirDanio");
    private static readonly int _hashMorir = Animator.StringToHash("muerte");

    [Header("Sonidos")]
    public AudioClip SonidoRecibirDanio;
    public AudioClip SonidoMuerte;
    public AudioClip SonidoCargaAtaque;

    public enum PatronAtaque { GolpeDirecto, Ola, Encierro }

    [Header("Patron: Ola")]
    public int ExplosionesPorOla = 5;
    public int MaxExplosionesOla = 12;
    public float SeparacionOla = 1.1f;
    public float IntervaloOla = 0.18f;

    [Header("Patron: Encierro")]
    public float AperturaEncierro = 3f;
    public int PasosEncierro = 2;
    public float RetrasoCierreEncierro = 0.5f;

    [Header("Segunda fase")]
    [Tooltip("Multiplica los tiempos entre explosiones en la segunda fase (menor = mas rapido)")]
    [Range(0.3f, 1f)] public float RitmoSegundaFase = 0.65f;

    [Header("Escalada de patrones")]
    [Range(0f, 1f)] public float ProbabilidadOlaFase1 = 0.4f;
    [Range(0f, 1f)] public float ProbabilidadGolpeFase2 = 0.15f;

    private Coroutine _patronActual;
    private PatronAtaque? _ultimoPatron;

    private bool EnSegundaFase => Vida <= _vidaInicial / 2;
    private float Ritmo => EnSegundaFase ? RitmoSegundaFase : 1f;
    private float DistanciaAlJugador => _jugador == null ? 0f : Mathf.Abs(_jugador.position.x - transform.position.x);

    // Start is called before the first frame update
    void Start()
    {
        base.Awake();
    }

    // Update is called once per frame
    void Update()
    {
        if (_muerto) return;
        SpawnearObjetoVital();
        if (JugadorDetectado() && PuedeAtacar)
        {
            _atacando = true;
            _animator.SetTrigger(_hashCargandoAtaque);
        }
    }
    public override void Morir()
    {
        Destroy(gameObject);
    }

    public void AtaqueCorrutina()
    {
        _patronActual = StartCoroutine(Atacar());
    }

    protected override IEnumerator Atacar()
    {
        if (_jugador == null) { TerminarPatron(); yield break; }

        PatronAtaque patron = ElegirPatron();
        _ultimoPatron = patron;

        switch (patron)
        {
            case PatronAtaque.Ola:      yield return Ola(); break;
            case PatronAtaque.Encierro: yield return Encierro(); break;
            default:                    GolpeDirecto(); break;
        }
        TerminarPatron();
    }

    private void TerminarPatron()
    {
        _atacando = false;
        _patronActual = null;
        RetrasarAtaque(EnSegundaFase ? CooldownSegundaFase : CooldownAtaque);
    }

    // Decide que patron usa Mitox en este ataque.
    // Datos utiles: EnSegundaFase, _ultimoPatron (null en el primer ataque),
    // DistanciaAlJugador, y Random.value / Random.Range.
    private PatronAtaque ElegirPatron()
    {
        // Escalada: presenta el ataque basico, luego mezcla la Ola y al final encadena patrones especiales
        if (_ultimoPatron == null) return PatronAtaque.GolpeDirecto;

        if (!EnSegundaFase)
        {
            // Fase 1: tras cada Ola deja un respiro con un golpe simple; si no, Ola con ProbabilidadOlaFase1
            if (_ultimoPatron == PatronAtaque.Ola) return PatronAtaque.GolpeDirecto;
            return Random.value < ProbabilidadOlaFase1 ? PatronAtaque.Ola : PatronAtaque.GolpeDirecto;
        }

        // Fase 2: casi siempre especiales y nunca el mismo especial dos veces seguidas
        if (Random.value < ProbabilidadGolpeFase2 && _ultimoPatron != PatronAtaque.GolpeDirecto)
            return PatronAtaque.GolpeDirecto;
        if (_ultimoPatron == PatronAtaque.Ola) return PatronAtaque.Encierro;
        if (_ultimoPatron == PatronAtaque.Encierro) return PatronAtaque.Ola;
        // Viene de un golpe simple: lejos lo alcanza la Ola, cerca lo atrapa el Encierro
        return DistanciaAlJugador > AperturaEncierro ? PatronAtaque.Ola : PatronAtaque.Encierro;
    }

    // --- Patrones ---

    // Una explosion justo donde esta el jugador (el ataque clasico)
    private void GolpeDirecto()
    {
        EjecutarGolpe(PosicionEnSuelo(_jugador.position.x), Golpe);
    }

    // Una fila de explosiones que avanza desde Mitox hacia el jugador y lo sobrepasa.
    // Se esquiva atravesando una explosion durante su aviso o alejandose mas rapido que la ola.
    private IEnumerator Ola()
    {
        float direccion = Mathf.Sign(_jugador.position.x - transform.position.x);
        int cantidad = Mathf.Clamp(Mathf.CeilToInt(DistanciaAlJugador / SeparacionOla) + 2, ExplosionesPorOla, MaxExplosionesOla);
        float intervalo = IntervaloOla * Ritmo;

        for (int i = 1; i <= cantidad; i++)
        {
            EjecutarGolpe(PosicionEnSuelo(transform.position.x + direccion * SeparacionOla * i), Golpe);
            yield return new WaitForSeconds(intervalo);
        }
    }

    // Dos muros a los lados del jugador que se van cerrando hasta el centro.
    // Se esquiva saliendo por un muro mientras todavia esta avisando, antes de que se cierre.
    private IEnumerator Encierro()
    {
        float centro = _jugador.position.x; // se fija al inicio: el jugador debe moverse
        float retraso = RetrasoCierreEncierro * Ritmo;

        for (int paso = 0; paso < PasosEncierro; paso++)
        {
            float apertura = AperturaEncierro * (1f - (float)paso / PasosEncierro);
            EjecutarGolpe(PosicionEnSuelo(centro - apertura), Golpe);
            EjecutarGolpe(PosicionEnSuelo(centro + apertura), Golpe);
            yield return new WaitForSeconds(retraso);
        }
        EjecutarGolpe(PosicionEnSuelo(centro), Golpe);
    }

    private Vector2 PosicionEnSuelo(float x) => new Vector2(x, transform.position.y);
    protected override void EjecutarGolpe(Vector2 posicion, GameObject golpe)
    {
        Instantiate(golpe, posicion, Quaternion.identity);
    }

    public override void RecibirDanio(int danio)
    {
        Vida -= danio;
        // Cancela la carga o el patron en curso (golpearlo corta la ola/encierro) y retrasa el siguiente ataque
        if (_patronActual != null)
        {
            StopCoroutine(_patronActual);
            _patronActual = null;
        }
        _atacando = false;
        RetrasarAtaque(TiempoRecuperacion);
        if (Vida <= 0)
        {
            _muerto = true;
            GestorSonidos.Reproducir(SonidoMuerte);
            _animator.SetTrigger(_hashMorir);
            return;
        }
        GestorSonidos.Reproducir(SonidoRecibirDanio);
        _animator.SetTrigger(_hashRecibirDanio);
    }

    public void SonidoAtaque()
    {
        GestorSonidos.Reproducir(SonidoCargaAtaque);
    }

}
