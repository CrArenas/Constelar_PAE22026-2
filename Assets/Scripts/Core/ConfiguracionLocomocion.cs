using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>
    /// Velocidad de locomoción única para todo el juego. Rango cómodo en VR: 1.4 m/s (caminar) a ~2 m/s;
    /// por encima de ~3 m/s la mayoría de jugadores se marea.
    /// </summary>
    [CreateAssetMenu(menuName = "Teatro Celestial/Configuración de locomoción", fileName = "ConfiguracionLocomocion")]
    public class ConfiguracionLocomocion : ScriptableObject
    {
        [Range(1f, 3f)] public float velocidadMovimiento = 1.8f;
    }
}
