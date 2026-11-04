using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>
    /// Cuando la cabeza del jugador entra en la zona del portal, funde a negro y carga la escena destino.
    /// Se sigue la cámara (no física) porque el XR Origin se mueve sin Rigidbody.
    /// </summary>
    public class PortalTeleport : MonoBehaviour
    {
        [SerializeField] string escenaDestino;
        [SerializeField] Collider zona;
        [SerializeField] float fadeOutDuration = 0.3f;

        Transform head;
        bool activado;

        void Start()
        {
            if (Camera.main != null)
                head = Camera.main.transform;
        }

        void Update()
        {
            if (activado || head == null || zona == null)
                return;

            var p = head.position;
            if ((zona.ClosestPoint(p) - p).sqrMagnitude < 1e-6f)
            {
                activado = true;
                StartCoroutine(CambioEscena.Ir(escenaDestino, fadeOutDuration));
            }
        }
    }
}
