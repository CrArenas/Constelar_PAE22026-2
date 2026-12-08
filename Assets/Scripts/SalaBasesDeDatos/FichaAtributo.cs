using System.Collections;
using TMPro;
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
    /// Mientras está en la mano, encima flota una placa que explica su tipo de dato.
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody), typeof(BloqueoAgarre))]
    public class FichaAtributo : MonoBehaviour
    {
        [SerializeField] TipoDato tipo;
        [SerializeField] float radioDeteccion = 0.05f;
        [SerializeField] float fuerzaRebote = 1.5f;
        [Tooltip("Altura de la placa explicativa sobre la ficha mientras se sostiene.")]
        [SerializeField] float alturaExplicacion = 0.16f;
        [SerializeField] Color colorExplicacion = new Color(0.91f, 0.76f, 0.42f);

        public TipoDato Tipo => tipo;

        XRGrabInteractable grab;
        Rigidbody rb;
        TextMeshPro explicacion;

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

        void OnDestroy()
        {
            if (explicacion != null)
                Destroy(explicacion.gameObject);
        }

        void OnAgarrada(SelectEnterEventArgs args)
        {
            bool enMano = args.interactorObject is not XRSocketInteractor;
            if (enMano)
                rb.constraints = RigidbodyConstraints.None;
            MostrarExplicacion(enMano);
        }

        void OnSoltada(SelectExitEventArgs args)
        {
            if (args.interactorObject is XRSocketInteractor)
                return;
            MostrarExplicacion(false);
            if (args.isCanceled)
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

        void MostrarExplicacion(bool mostrar)
        {
            if (mostrar && explicacion == null)
            {
                // Sin padre: la placa sigue a la ficha sin girar con ella (ver LateUpdate).
                string nombre = tipo == TipoDato.PK ? "PRIMARY KEY" : tipo.ToString();
                explicacion = Etiqueta.Crear($"{nombre}\n<size=55%><color=#E8F4FF>{tipo.Explicacion()}</color></size>", null,
                    transform.position + Vector3.up * alturaExplicacion, colorExplicacion, 0.55f, 0.2f, 0.5f, mirarJugador: true, placa: true);
                explicacion.name = "Explicacion " + nombre;
            }
            if (explicacion != null)
                explicacion.gameObject.SetActive(mostrar);
        }

        void LateUpdate()
        {
            if (explicacion != null && explicacion.gameObject.activeSelf)
                explicacion.transform.position = transform.position + Vector3.up * alturaExplicacion;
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
