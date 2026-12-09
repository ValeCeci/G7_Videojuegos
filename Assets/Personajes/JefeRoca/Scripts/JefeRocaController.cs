using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JefeRocaController : Jefe
{
    private static readonly int _hashCargandoAtaque = Animator.StringToHash("cargandoAtaque");
    private static readonly int _hashRecibirDanio = Animator.StringToHash("recibirDanio");
    private static readonly int _hashMorir = Animator.StringToHash("muerte");

    [Header("Sonidos")]
    public AudioClip SonidoRecibirDanio;
    public AudioClip SonidoMuerte;
    public AudioClip SonidoCargaAtaque;

    public enum PatronRoca { Persecucion, Pilares, Sacudida }

    [Header("Ciclo de patrones")]
    public PatronRoca[] CicloPrimeraFase = { PatronRoca.Persecucion, PatronRoca.Pilares };
    public PatronRoca[] CicloSegundaFase = { PatronRoca.Sacudida, PatronRoca.Persecucion, PatronRoca.Pilares };

    [Header("Patron: Persecucion")]
    public int GolpesPersecucion = 3;
    public float IntervaloPersecucion = 0.7f;
    [Tooltip("Cada golpe multiplica el intervalo por este valor (menor = acelera mas)")]
    [Range(0.5f, 1f)] public float AceleracionPersecucion = 0.75f;
    public float IntervaloMinimoPersecucion = 0.3f;

    [Header("Patron: Pilares")]
    public int PilaresPorLado = 3;
    public float SeparacionPilares = 1.6f;
    public float RetrasoEntrePilares = 0.8f;

    [Header("Patron: Sacudida")]
    public int AnillosSacudida = 4;
    public float SeparacionSacudida = 1.3f;
    public float IntervaloSacudida = 0.25f;

    private Coroutine _patronActual;
    private int _indiceCiclo;
    private bool _cicloSegundaFaseIniciado;

    private bool EnSegundaFase => Vida <= _vidaInicial / 2;

    // Start is called before the first frame update
    void Start()
    {
        base.Awake();
    }

    // Update is called once per frame
    void Update()
    {
        if(_muerto) return;
        SpawnearObjetoVital();
        if (JugadorDetectado() && PuedeAtacar)
        {
            _atacando = true;
            _animator.SetTrigger(_hashCargandoAtaque);
            GestorSonidos.Reproducir(SonidoCargaAtaque);
        }
    }

    public void AtaqueCorrutina()
    {
        _patronActual = StartCoroutine(Atacar());
    }

    protected override IEnumerator Atacar()
    {
        if (_jugador == null) { TerminarPatron(); yield break; }

        switch (SiguientePatronDelCiclo())
        {
            case PatronRoca.Persecucion: yield return Persecucion(); break;
            case PatronRoca.Pilares:     yield return Pilares(); break;
            case PatronRoca.Sacudida:    yield return Sacudida(); break;
        }
        TerminarPatron();
    }

    private void TerminarPatron()
    {
        _atacando = false;
        _patronActual = null;
        RetrasarAtaque(EnSegundaFase ? CooldownSegundaFase : CooldownAtaque);
    }

    // Ciclo fijo y aprendible: el jugador puede memorizar que viene despues.
    // Al entrar en la segunda fase el ciclo cambia y empieza desde el principio.
    private PatronRoca SiguientePatronDelCiclo()
    {
        PatronRoca[] ciclo = EnSegundaFase ? CicloSegundaFase : CicloPrimeraFase;
        if (EnSegundaFase && !_cicloSegundaFaseIniciado)
        {
            _cicloSegundaFaseIniciado = true;
            _indiceCiclo = 0;
        }
        if (ciclo == null || ciclo.Length == 0) return PatronRoca.Persecucion;
        PatronRoca patron = ciclo[_indiceCiclo % ciclo.Length];
        _indiceCiclo++;
        return patron;
    }

    // --- Patrones ---

    // Varios pisotones seguidos, cada uno donde esta el jugador AHORA y cada vez mas rapidos.
    // Se esquiva no parando de moverse.
    private IEnumerator Persecucion()
    {
        int golpes = EnSegundaFase ? GolpesPersecucion + 1 : GolpesPersecucion;
        float intervalo = IntervaloPersecucion;

        for (int i = 0; i < golpes; i++)
        {
            EjecutarGolpe(PosicionEnSuelo(_jugador.position.x), Golpe);
            yield return new WaitForSeconds(intervalo);
            intervalo = Mathf.Max(IntervaloMinimoPersecucion, intervalo * AceleracionPersecucion);
        }
    }

    // Una fila de pilares alrededor del jugador que estallan alternados: primero los pares
    // (incluido el que tiene debajo), luego los impares. Se esquiva cambiando de hueco al ritmo.
    private IEnumerator Pilares()
    {
        float centro = _jugador.position.x;
        int repeticiones = EnSegundaFase ? 2 : 1;

        for (int r = 0; r < repeticiones; r++)
        {
            for (int grupo = 0; grupo < 2; grupo++)
            {
                for (int k = -PilaresPorLado; k <= PilaresPorLado; k++)
                {
                    if (Mathf.Abs(k) % 2 == grupo)
                        EjecutarGolpe(PosicionEnSuelo(centro + k * SeparacionPilares), Golpe);
                }
                yield return new WaitForSeconds(RetrasoEntrePilares);
            }
        }
    }

    // Anillos de roca que salen del jefe hacia los dos lados a la vez.
    // Castiga quedarse pegado al jefe: hay que alejarse o cruzar un anillo mientras avisa.
    private IEnumerator Sacudida()
    {
        for (int i = 1; i <= AnillosSacudida; i++)
        {
            float x = transform.position.x;
            EjecutarGolpe(PosicionEnSuelo(x - i * SeparacionSacudida), Golpe);
            EjecutarGolpe(PosicionEnSuelo(x + i * SeparacionSacudida), Golpe);
            yield return new WaitForSeconds(IntervaloSacudida);
        }
    }

    private Vector2 PosicionEnSuelo(float x) => new Vector2(x, transform.position.y);

    protected override void EjecutarGolpe(Vector2 posicion, GameObject golpe)
    {
        Instantiate( golpe, posicion, Quaternion.identity);
    }


    public override void RecibirDanio(int danio)
    {
        Vida -= danio;
        // Cancela la carga o el patron en curso (golpearlo corta la secuencia) y retrasa el siguiente ataque
        if (_patronActual != null)
        {
            StopCoroutine(_patronActual);
            _patronActual = null;
        }
        _atacando = false;
        RetrasarAtaque(TiempoRecuperacion);
        if(Vida <= 0)
        {
            _muerto = true;
            GestorSonidos.Reproducir(SonidoMuerte);
            _animator.SetTrigger(_hashMorir);
            return;
        }
        GestorSonidos.Reproducir(SonidoRecibirDanio);
        _animator.SetTrigger(_hashRecibirDanio);
    }

    public override void Morir()
    {
        Destroy(gameObject);
    }
}
