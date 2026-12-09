using UnityEngine;
using UnityEngine.UI;

// Va en el objeto BarraJefe del HUD. La ZonaJefe le indica que jefe mostrar al empezar la pelea.
public class BarraVidaJefe : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Imagen 'Relleno' con Image Type = Filled")]
    public Image Relleno;

    [Header("Animacion")]
    [Tooltip("Que tan rapido baja la barra hacia la vida real (mayor = mas rapido)")]
    public float VelocidadRelleno = 4f;

    private Jefe _jefe;

    void Awake()
    {
        // Oculta hasta que empiece una pelea. Si el objeto empezo desactivado, Awake corre
        // dentro de Mostrar() al activarlo: ahi _jefe ya esta asignado y no debe ocultarse.
        if (_jefe == null) gameObject.SetActive(false);
    }

    public void Mostrar(Jefe jefe)
    {
        _jefe = jefe;
        Relleno.fillAmount = jefe.VidaNormalizada;
        gameObject.SetActive(true);
    }

    void Update()
    {
        // El jefe se destruye al morir: se vacia la barra y se oculta
        if (_jefe == null)
        {
            Relleno.fillAmount = Mathf.MoveTowards(Relleno.fillAmount, 0f, VelocidadRelleno * Time.deltaTime);
            if (Relleno.fillAmount <= 0f) gameObject.SetActive(false);
            return;
        }

        // Baja suave hacia la vida real en vez de saltar de golpe
        Relleno.fillAmount = Mathf.MoveTowards(Relleno.fillAmount, _jefe.VidaNormalizada, VelocidadRelleno * Time.deltaTime);
    }
}
