using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [Header("Vidas")]
    public Sprite[] Vidas;
    public GameObject ContenedorVida;

    [Header("Poción")]
    public Sprite[] Pociones;
    public GameObject ContenedorPocion;
    public int CargasPocion;
    public AudioClip SonidoPocion;

    [Header("Ala")]
    public Sprite[] Alas;
    public GameObject ContenedorAla;
    public int CargaAla = 0;

    void Start()
    {
        CargasPocion = Pociones.Length - 1;

        // Muestra las alas que ya lleva la partida (vienen de niveles anteriores o de antes de morir)
        if (Alas.Length > 0)
        {
            CargaAla = Mathf.Min(ProgresoPartida.Alas, Alas.Length - 1);
            ActualizarSpriteAla(Alas[CargaAla]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ActualizarVidas(int vidas)
    {
        // La vida puede bajar de 0 con un golpe fuerte; se limita al rango del array
        int indice = Mathf.Clamp(vidas, 0, Vidas.Length - 1);
        ActualizarSpriteVida(Vidas[indice]);
    }

    private void ActualizarSpriteVida(Sprite sprite)
    {
        ContenedorVida.GetComponent<Image>().sprite = sprite;
    }

    public void ActualizarPocion()
    {
        if(CargasPocion > 0)
        {
            ActualizarSpritePocion(Pociones[CargasPocion - 1]);
            CargasPocion--;
            GestorSonidos.Reproducir(SonidoPocion);
        }
    }

    private void ActualizarSpritePocion(Sprite sprite)
    {
        ContenedorPocion.GetComponent<Image>().sprite = sprite;
    }

    public void ActualizarAla()
    {
        if(CargaAla < Alas.Length - 1)
        {
            CargaAla++;
            ActualizarSpriteAla(Alas[CargaAla]);
        }
    }

    private void ActualizarSpriteAla(Sprite sprite)
    {
        ContenedorAla.GetComponent<Image>().sprite = sprite;
    }

}
