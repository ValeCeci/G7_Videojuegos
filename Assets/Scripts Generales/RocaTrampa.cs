using UnityEngine;

// Roca de la Trampa: cuelga quieta hasta que la Zona de Activacion (CaidaObjeto) le da gravedad.
// Mientras cae, si golpea al jugador lo mata; al tocar cualquier cosa se detiene y reproduce "impacto".
[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class RocaTrampa : MonoBehaviour
{
    private static readonly int _hashImpacto = Animator.StringToHash("impacto");

    [Header("Sonido")]
    public AudioClip SonidoImpacto;

    [Header("Despues del impacto")]
    [Tooltip("Si esta activo, la roca desaparece al terminar la animacion de impacto")]
    public bool DestruirTrasImpacto = true;
    [Tooltip("Segundos tras el impacto antes de destruirla (duracion del clip Impacto)")]
    public float RetrasoDestruccion = 0.66f;
    [Tooltip("Objeto que se destruye tras el impacto (el padre 'Trampa', asi se va tambien la Zona de Activacion). Vacio = solo la roca")]
    public GameObject ObjetoADestruir;

    private Rigidbody2D _rb;
    private Animator _animator;
    private bool _cayendo = false;
    private bool _impactada = false;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        // Cuelga inmovil: sin esto el jugador podria empujarla desde abajo (es un cuerpo Dynamic)
        _rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    void FixedUpdate()
    {
        // CaidaObjeto activa la trampa subiendo la gravedad: esa es la senal de que empieza a caer
        if (!_cayendo && !_impactada && _rb.gravityScale > 0f)
        {
            _cayendo = true;
            // Cae recta: solo se mueve en Y
            _rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_cayendo || _impactada) return;

        if (collision.collider.CompareTag("Player"))
        {
            PlayerController jugador = collision.collider.GetComponent<PlayerController>();
            if (jugador != null) jugador.Matar();
        }
        Impactar();
    }

    private void Impactar()
    {
        _impactada = true;
        _cayendo = false;

        // Se queda donde golpeo, sin rebotar ni seguir cayendo
        _rb.velocity = Vector2.zero;
        _rb.constraints = RigidbodyConstraints2D.FreezeAll;

        _animator.SetTrigger(_hashImpacto);
        GestorSonidos.Reproducir(SonidoImpacto);

        if (DestruirTrasImpacto)
            Destroy(ObjetoADestruir != null ? ObjetoADestruir : gameObject, RetrasoDestruccion);
    }
}
