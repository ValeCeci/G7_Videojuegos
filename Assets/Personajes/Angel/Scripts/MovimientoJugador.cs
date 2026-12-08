using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadMovimiento;
    public float velocidadCorrer;
    public float fuerzaSalto;
    public float margenCambioDireccion = 0.1f;


    [Header("Detección de suelo")]
    public Transform puntoSuelo;
    public float radioSuelo = 0.2f;
    public LayerMask capaSuelo;

    private Rigidbody2D rb2D;
    private Animator animator;
    private float entradaHorizontal;
    private bool quiereSaltar;
    private bool enSuelo;
    private bool corriendo;
    private float tiempoSinEntrada;
    private float tiempoUltimoSalto = -1f;
    private PlataformaMovil _plataforma;

    // Tras saltar se ignora el suelo este tiempo para que la subida inicial cuente como salto
    private const float VentanaSalto = 0.15f;

    // Lo activa PlayerController durante el rebote para que el movimiento no pise la velocidad
    public bool MovimientoBloqueado { get; set; }

    private static readonly int EstaCaminandoHash = Animator.StringToHash("caminando");
    private static readonly int EnSueloHash = Animator.StringToHash("enSuelo");
    private static readonly int VelocidadYHash = Animator.StringToHash("velocidadY");
    private static readonly int CorriendoHash = Animator.StringToHash("corriendo");

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (MenuPausa.JuegoPausado) return;

        entradaHorizontal = Input.GetAxisRaw("Horizontal");
        corriendo = entradaHorizontal != 0 && Input.GetKey(KeyCode.LeftShift);

        // Al cambiar de direccion el eje pasa por 0 unos frames; se aplica un margen para que el Animator no vaya a Idle
        tiempoSinEntrada = entradaHorizontal != 0 ? 0f : tiempoSinEntrada + Time.deltaTime;
        bool hayEntrada = tiempoSinEntrada < margenCambioDireccion;

        animator.SetBool(EstaCaminandoHash, hayEntrada);
        animator.SetBool(CorriendoHash, hayEntrada && Input.GetKey(KeyCode.LeftShift));
        animator.SetBool(EnSueloHash, enSuelo);

        if (Input.GetButtonDown("Jump"))
            quiereSaltar = true;
    }

    private void FixedUpdate()
    {
        enSuelo = Physics2D.OverlapCircle(puntoSuelo.position, radioSuelo, capaSuelo);
        // En suelo la velocidad vertical oscila cerca de 0 (esquinas de plataformas, saltos que apenas llegan al pico)
        // y haria saltar el Animator entre jump y fall; solo se reporta si estamos en el aire o acabamos de saltar
        bool saltandoRecien = Time.time - tiempoUltimoSalto < VentanaSalto;
        animator.SetFloat(VelocidadYHash, enSuelo && !saltandoRecien ? 0f : rb2D.velocity.y);

        if (!MovimientoBloqueado)
        {
            ControlarMovimientoHorizontal();
        }
        ControlarSalto();
    }

    private void ControlarMovimientoHorizontal()
    {
        float velocidadActual = corriendo ? velocidadCorrer : velocidadMovimiento;
        // Sobre una plataforma movil se hereda solo su velocidad horizontal; la vertical ya la resuelven colision y gravedad
        float arrastreX = _plataforma != null ? _plataforma.VelocidadActual.x : 0f;
        rb2D.velocity = new Vector2(entradaHorizontal * velocidadActual + arrastreX, rb2D.velocity.y);

        if ((entradaHorizontal > 0 && !MirandoALaDerecha()) || (entradaHorizontal < 0 && MirandoALaDerecha()))
            Girar();
    }

    private void ControlarSalto()
    {
        if (quiereSaltar && enSuelo)
        {
            rb2D.velocity = new Vector2(rb2D.velocity.x, fuerzaSalto);
            tiempoUltimoSalto = Time.time;
        }
        quiereSaltar = false;
    }

    private void Girar()
    {
        Vector3 escala = transform.localScale;
        escala.x *= -1;
        transform.localScale = escala;
    }

    private bool MirandoALaDerecha()
    {
        return transform.localScale.x > 0;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.TryGetComponent(out PlataformaMovil p)) _plataforma = p;
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.TryGetComponent(out PlataformaMovil _)) _plataforma = null;
    }

    private void OnDrawGizmosSelected()
    {
        if (puntoSuelo != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(puntoSuelo.position, radioSuelo);
        }
    }
}
