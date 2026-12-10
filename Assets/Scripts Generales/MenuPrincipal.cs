using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPrincipal : MonoBehaviour
{
   public GameObject menuOpciones;
   public GameObject menuPrincipal;

    [Header("Opciones")]
    public Slider SliderMusica;
    public Slider SliderEfectos;
    public Toggle TogglePantallaCompleta;

    void Start()
    {
        // Puede que MusicaDeEscena aun no haya creado el gestor (el orden de Start no esta garantizado)
        if (GestorMusica.Instancia == null)
            new GameObject("GestorMusica", typeof(GestorMusica));

        // SetValueWithoutNotify: muestra el valor guardado sin disparar el listener (no re-guarda nada)
        if (SliderMusica != null)
        {
            SliderMusica.SetValueWithoutNotify(GestorMusica.Instancia.Volumen);
            SliderMusica.onValueChanged.AddListener(CambiarVolumenMusica);
        }
        if (SliderEfectos != null)
        {
            SliderEfectos.SetValueWithoutNotify(GestorSonidos.Volumen);
            SliderEfectos.onValueChanged.AddListener(CambiarVolumenEfectos);
        }
        if (TogglePantallaCompleta != null)
        {
            TogglePantallaCompleta.SetIsOnWithoutNotify(Screen.fullScreen);
            TogglePantallaCompleta.onValueChanged.AddListener(CambiarPantallaCompleta);
        }
    }

    public void CambiarVolumenMusica(float volumen)
    {
        GestorMusica.Instancia?.CambiarVolumen(volumen);
    }

    public void CambiarVolumenEfectos(float volumen)
    {
        GestorSonidos.CambiarVolumen(volumen);
    }

    public void CambiarPantallaCompleta(bool activa)
    {
        // Unity recuerda este modo entre sesiones por su cuenta en las builds de escritorio
        Screen.fullScreenMode = activa ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
    }

    public void AbrirMenuOpciones()
    {
        menuOpciones.SetActive(true);
        menuPrincipal.SetActive(false);
    }

    public void AbrirMenuPrincipal()
    {
        menuOpciones.SetActive(false);
        menuPrincipal.SetActive(true);
    }

    public void SalirDelJuego()
    {
        Application.Quit();
    }

    public void Jugar()
    {
        ProgresoPartida.Reiniciar(); // Partida nueva: sin alas ni dano extra
        SceneManager.LoadScene("IslaTierra");
    }

}
