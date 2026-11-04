using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Conector hembra (llave primaria) en el costado de una tabla. Recibe clavijas FK de otras tablas
    /// y le pasa el intento a <see cref="RetoRelaciones"/>, que decide si la relación es válida.
    /// </summary>
    public class ConectorPK : XRSocketInteractor
    {
        [Header("Reto")]
        [SerializeField] TablaReto tabla;
        [SerializeField] RetoRelaciones reto;

        public TablaReto Tabla => tabla;

        static ClavijaFK Clavija(IXRInteractable i) => i.transform.GetComponent<ClavijaFK>();

        bool Acepta(ClavijaFK c) => c != null && c.TablaOrigen != tabla;

        public override bool CanHover(IXRHoverInteractable interactable) =>
            base.CanHover(interactable) && Acepta(Clavija(interactable));

        public override bool CanSelect(IXRSelectInteractable interactable) =>
            base.CanSelect(interactable) && Acepta(Clavija(interactable));

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            reto.Intentar(Clavija(args.interactableObject), this);
        }
    }
}
