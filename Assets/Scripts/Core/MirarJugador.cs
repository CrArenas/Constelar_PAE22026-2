using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>
    /// Mantiene un texto o cartel de frente a la cabeza del jugador desde cualquier ángulo,
    /// también al mirarlo desde arriba o desde abajo.
    /// </summary>
    public class MirarJugador : MonoBehaviour
    {
        Transform cabeza;

        void LateUpdate()
        {
            if (cabeza == null)
            {
                if (Camera.main == null)
                    return;
                cabeza = Camera.main.transform;
            }
            var dir = transform.position - cabeza.position;
            if (dir.sqrMagnitude > 1e-4f)
                transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }
    }
}
