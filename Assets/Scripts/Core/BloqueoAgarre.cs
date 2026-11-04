using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial
{
    /// <summary>
    /// Decide si la mano puede agarrar el objeto. Los sockets siempre pueden sostenerlo, así que
    /// bloquear no saca el objeto de donde está encajado (desactivar el XRGrabInteractable sí lo haría).
    /// </summary>
    [RequireComponent(typeof(XRBaseInteractable))]
    public class BloqueoAgarre : MonoBehaviour, IXRSelectFilter
    {
        [SerializeField] bool permitido = true;

        public bool Permitido
        {
            get => permitido;
            set => permitido = value;
        }

        public bool canProcess => isActiveAndEnabled;

        void Awake() => GetComponent<XRBaseInteractable>().selectFilters.Add(this);

        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) =>
            permitido || interactor is XRSocketInteractor;
    }
}
