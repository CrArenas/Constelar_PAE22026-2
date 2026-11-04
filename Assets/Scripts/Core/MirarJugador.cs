using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>Mantiene un texto o cartel orientado hacia la cabeza del jugador.</summary>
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
            var dir = Vector3.ProjectOnPlane(transform.position - cabeza.position, Vector3.up);
            if (dir.sqrMagnitude > 1e-4f)
                transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }
    }
}
