using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Ficha de atributo que el jugador agarra y encaja en un socket.
    /// Nace congelada (quieta en el cofre); al agarrarla con la mano queda libre con física normal.
    /// Si se suelta sobre un socket de otro tipo, rebota y el socket destella en rojo.
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody), typeof(BloqueoAgarre))]
    public class FichaAtributo : MonoBehaviour
    {
        [SerializeField] TipoDato tipo;
        [SerializeField] float radioDeteccion = 0.05f;
        [SerializeField] float fuerzaRebote = 1.5f;

        public TipoDato Tipo => tipo;

        XRGrabInteractable grab;
        Rigidbody rb;

        void Awake()
        {
            grab = GetComponent<XRGrabInteractable>();
            rb = GetComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }

        void OnEnable()
        {
            grab.selectEntered.AddListener(OnAgarrada);
            grab.selectExited.AddListener(OnSoltada);
        }

        void OnDisable()
        {
            grab.selectEntered.RemoveListener(OnAgarrada);
            grab.selectExited.RemoveListener(OnSoltada);
        }

        void OnAgarrada(SelectEnterEventArgs args)
        {
            if (args.interactorObject is not XRSocketInteractor)
                rb.constraints = RigidbodyConstraints.None;
        }

        void OnSoltada(SelectExitEventArgs args)
        {
            if (args.isCanceled || args.interactorObject is XRSocketInteractor)
                return;

            SocketAtributo equivocado = null;
            foreach (var col in Physics.OverlapSphere(transform.position, radioDeteccion, ~0, QueryTriggerInteraction.Collide))
            {
                var socket = col.GetComponent<SocketAtributo>();
                if (socket == null)
                    continue;
                if (socket.Acepta(this) && !socket.hasSelection)
                    return; // El socket correcto la va a tomar.
                if (!socket.Acepta(this))
                    equivocado = socket;
            }

            if (equivocado == null)
                return;

            equivocado.MostrarError();
            if (args.interactorObject is XRBaseInputInteractor mano)
                mano.SendHapticImpulse(0.6f, 0.15f);
            StartCoroutine(Rebotar(equivocado.transform.position));
        }

        IEnumerator Rebotar(Vector3 desde)
        {
            // Esperar un paso de física para no pisar la velocidad de lanzamiento que aplica XRI al soltar.
            yield return new WaitForFixedUpdate();
            var dir = (transform.position - desde).normalized + Vector3.up * 0.5f;
            rb.linearVelocity = dir.normalized * fuerzaRebote;
        }
    }
}
