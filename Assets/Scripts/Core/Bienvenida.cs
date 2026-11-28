using System.Collections;
using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>
    /// Muestra el mensaje de bienvenida al abrir la aplicación. Solo la primera vez: al volver al lobby
    /// desde una sala no se repite (el jugador puede reabrirlo con <see cref="ReabrirInstrucciones"/>).
    /// </summary>
    public class Bienvenida : MonoBehaviour
    {
        [SerializeField] PanelInstruccion panel;
        [SerializeField] FaseInstruccion bienvenida;
        [Tooltip("Espera tras cargar la escena, para que la cámara ya esté en su sitio.")]
        [SerializeField] float espera = 1f;

        static bool mostrada;

        IEnumerator Start()
        {
            if (mostrada)
            {
                panel.Recordar(bienvenida);
                yield break;
            }
            mostrada = true;
            yield return new WaitForSeconds(espera);
            panel.Mostrar(bienvenida, null);
        }
    }
}
