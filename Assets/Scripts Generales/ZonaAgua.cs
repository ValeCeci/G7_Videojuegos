using UnityEngine;

// Mata al jugador al tocar el agua. Va en el Tilemap del agua junto a un TilemapCollider2D con Is Trigger activado.
// El Game Over lo muestra PlayerController al morir, igual que con cualquier otra muerte.
public class ZonaAgua : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        var jugador = collision.GetComponentInParent<PlayerController>();

        // MorirPorAgua ya ignora llamadas repetidas si el jugador esta muerto
        if (jugador != null)
            jugador.MorirPorAgua();
    }
}
