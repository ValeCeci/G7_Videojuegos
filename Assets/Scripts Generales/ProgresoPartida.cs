using System.Collections.Generic;
using UnityEngine;

// Progreso de la partida actual: sobrevive a morir (recarga de escena) y a pasar de nivel.
// Se reinicia al pulsar Jugar en el menu principal.
// PlayerController y HUD lo leen al empezar cada escena; Ala lo actualiza al recogerse.
public static class ProgresoPartida
{
    private static readonly HashSet<string> _alasRecogidas = new HashSet<string>();

    // Cuantas alas lleva el jugador en total (para el HUD)
    public static int Alas => _alasRecogidas.Count;

    // Dano que se suma al dano base del jugador
    public static int DanioExtra { get; private set; }

    public static bool AlaRecogida(string id) => _alasRecogidas.Contains(id);

    // Devuelve false si esa ala ya se habia recogido (no suma nada)
    public static bool RegistrarAla(string id, int aumentoDanio)
    {
        if (!_alasRecogidas.Add(id)) return false;
        DanioExtra += aumentoDanio;
        return true;
    }

    public static void Reiniciar()
    {
        _alasRecogidas.Clear();
        DanioExtra = 0;
    }

    // Por si el editor tiene desactivado el "Domain Reload": cada Play empieza limpio
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarAlIniciarJuego() => Reiniciar();
}
