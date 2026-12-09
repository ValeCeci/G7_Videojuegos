using System.Collections;
using UnityEngine;

public class ZonaJefe : MonoBehaviour
{

    [Header("Puertas")]
    [Tooltip("Puertas que se cierran al empezar la pelea y se abren al vencer al jefe")]
    public Puerta[] Puertas;

    [Header("Jefe")]
    public Jefe JefeDeZona;
    public float CooldownInicioPelea = 5f;
    [Tooltip("La BarraJefe del HUD de la escena (opcional)")]
    public BarraVidaJefe BarraVida;

    [Header("Musica")]
    public AudioClip MusicaJefe;
    public AudioClip MusicaTrasVictoria;



    private bool _jugadorDentro = false;
    private bool _puertaCerrada = false;
    private bool _peleaTerminada = false;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (_jugadorDentro && !_puertaCerrada)
        {
            JefeDeZona.IniciarPelea(CooldownInicioPelea);
            if (BarraVida != null) BarraVida.Mostrar(JefeDeZona);
            _puertaCerrada = true;
            foreach (Puerta puerta in Puertas)
                if (puerta != null) puerta.CerrarPuerta();
            GestorMusica.Instancia?.Reproducir(MusicaJefe);
        }
        else if (JefeDeZona == null && _puertaCerrada && !_peleaTerminada)
        {
            // Solo una vez: sin este flag se reabririan las puertas y reiniciaria la musica cada FixedUpdate
            _peleaTerminada = true;
            foreach (Puerta puerta in Puertas)
                if (puerta != null) puerta.AbrirPuerta();
            GestorMusica.Instancia?.Reproducir(MusicaTrasVictoria);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            _jugadorDentro = true;
        }
    }
}
