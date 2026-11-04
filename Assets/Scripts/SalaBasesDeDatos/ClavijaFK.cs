using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Conector macho (llave foránea) de una tabla. Mientras se lleva en la mano, un cable de luz
    /// lo une a su tabla; si se suelta fuera de un conector PK, se retrae (desaparece).
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable), typeof(LineRenderer), typeof(RepuestoFuente))]
    [RequireComponent(typeof(BloqueoAgarre))]
    public class ClavijaFK : MonoBehaviour
    {
        [SerializeField] TablaReto tablaOrigen;
        [SerializeField] Transform ancla;

        XRGrabInteractable grab;
        LineRenderer cable;
        XRBaseInputInteractor ultimaMano;

        public TablaReto TablaOrigen => tablaOrigen;
        public Vector3 PuntoAncla => ancla.position;

        void Awake()
        {
            grab = GetComponent<XRGrabInteractable>();
            cable = GetComponent<LineRenderer>();
            cable.enabled = false;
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
            if (args.interactorObject is XRSocketInteractor)
            {
                cable.enabled = false;
                return;
            }
            ultimaMano = args.interactorObject as XRBaseInputInteractor;
            cable.enabled = true;
        }

        void OnSoltada(SelectExitEventArgs args)
        {
            if (args.interactorObject is XRSocketInteractor)
                return;
            cable.enabled = false;
            StartCoroutine(RetraerSiNoConecto());
        }

        IEnumerator RetraerSiNoConecto()
        {
            // El socket toma la clavija unos frames después de soltarla.
            yield return new WaitForSeconds(0.3f);
            if (!grab.isSelected)
                Destroy(gameObject);
        }

        void LateUpdate()
        {
            if (cable.enabled)
                PuenteLuz.DibujarArco(cable, ancla.position, transform.position, 0.15f);
        }

        public void Vibrar() => ultimaMano?.SendHapticImpulse(0.7f, 0.2f);
    }
}
