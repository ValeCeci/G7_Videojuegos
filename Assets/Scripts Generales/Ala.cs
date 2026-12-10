using UnityEngine;

// Recogible que sube el dano del jugador. Se registra en ProgresoPartida, que dura toda la partida:
// el dano extra y el contador del HUD se conservan al morir y al pasar de nivel,
// y un ala ya recogida no vuelve a aparecer cuando la escena se recarga.
public class Ala : MonoBehaviour
{
    [Header("Mejora")]
    public int AumentoDanio = 1;

    [Header("Flotacion")]
    [Tooltip("Cuanto sube y baja, en unidades")]
    public float Amplitud = 0.15f;
    [Tooltip("Ciclos de subida y bajada por segundo")]
    public float Frecuencia = 0.8f;

    [Header("Sonido")]
    public AudioClip SonidoObtencion;

    private Vector3 _posicionInicial;
    private string _id;
    private float _desfase;

    void Awake()
    {
        // La posicion original identifica a cada ala; la escena va en el ID porque la lista es de toda la partida
        _posicionInicial = transform.position;
        _id = gameObject.scene.name + "_" + _posicionInicial.ToString("F2");
        // Cada ala empieza en un punto distinto del ciclo: varias juntas no flotan sincronizadas
        _desfase = Random.value * Mathf.PI * 2f;

        // Ya se recogio (antes de morir): no vuelve a aparecer. Su mejora ya la aplica PlayerController al iniciar
        if (ProgresoPartida.AlaRecogida(_id))
            Destroy(gameObject);
    }

    void Update()
    {
        float desplazamiento = Mathf.Sin(Time.time * Frecuencia * Mathf.PI * 2f + _desfase) * Amplitud;
        transform.position = _posicionInicial + Vector3.up * desplazamiento;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        // RegistrarAla devuelve false si ya contaba (p.ej. el jugador tiene dos colliders y entran a la vez)
        if (!ProgresoPartida.RegistrarAla(_id, AumentoDanio)) return;

        PlayerController jugador = collision.GetComponent<PlayerController>();
        if (jugador == null) jugador = FindAnyObjectByType<PlayerController>();
        if (jugador != null) jugador.Danio += AumentoDanio;

        HUD hud = FindAnyObjectByType<HUD>();
        if (hud != null) hud.ActualizarAla();

        GestorSonidos.Reproducir(SonidoObtencion);
        Destroy(gameObject);
    }
}
