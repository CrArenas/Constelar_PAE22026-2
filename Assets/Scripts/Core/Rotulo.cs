using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>
    /// Rótulo fijo de la escena (nombre de un portal, título del lobby), sobre una placa. El texto se crea al iniciar,
    /// en la posición del objeto y de cara a su eje +Z (o mirando al jugador).
    /// </summary>
    public class Rotulo : MonoBehaviour
    {
        [SerializeField, TextArea] string texto;
        [SerializeField] Color color = new Color(0.91f, 0.76f, 0.42f);
        [Tooltip("Caja del texto en metros; la letra se ajusta para caber.")]
        [SerializeField] Vector2 tamano = new Vector2(4f, 1f);
        [SerializeField] float letraMaxima = 5f;
        [SerializeField] bool mirarJugador;

        void Awake() =>
            Etiqueta.Crear(texto, transform, transform.position, color, tamano.x, tamano.y, letraMaxima, mirarJugador, transform.forward, placa: true);

        void OnDrawGizmos()
        {
            Gizmos.color = color;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(tamano.x, tamano.y, 0.01f));
        }
    }
}
