using UnityEngine;
using System.Collections;

// Mata al jugador al tocar el agua. Va en el Tilemap del agua junto a un TilemapCollider2D con Is Trigger activado.
public class ZonaAgua : MonoBehaviour
{
    private bool jugadorTocoAgua = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var jugador = collision.GetComponentInParent<PlayerController>();

        if (jugador != null && !jugadorTocoAgua)
        {
            jugadorTocoAgua = true;
            StartCoroutine(MostrarGameOverDespues(jugador));
        }       
    }

    private IEnumerator MostrarGameOverDespues(PlayerController jugador)
    {
        jugador.MorirPorAgua();
        yield return new WaitForSeconds(2f); 
        FindAnyObjectByType<GameOver>().MostrarGameOver();
    }
}
