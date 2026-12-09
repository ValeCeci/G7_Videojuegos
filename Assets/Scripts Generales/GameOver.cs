using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public GameObject gameOverPanel;

    public void MostrarGameOver()
    {
        Time.timeScale = 0f; // Pausa el juego
        gameOverPanel.SetActive(true);
    }

    public void ReiniciarJuego()
    {
        Time.timeScale = 1f; // Reanuda el juego
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAlMenuPrincipal()
    {
        Time.timeScale = 1f; // La pantalla pauso el juego: sin esto el menu cargaria congelado
        SceneManager.LoadScene("Menu Principal");
    }

    public void SalirDelJuego()
    {
        Application.Quit();
    }
}
