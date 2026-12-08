using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Win : MonoBehaviour
{
    public GameObject winPanel;

    void Start()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    public void MostrarWin()
    {
        Time.timeScale = 0f; // Pausa el juego
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }

    public void Inicio()
    {
        SceneManager.LoadScene("IslaTierra");
    }
}
