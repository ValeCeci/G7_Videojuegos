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

    void Start()
    {
        CargasPocion = Pociones.Length - 1;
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

}
