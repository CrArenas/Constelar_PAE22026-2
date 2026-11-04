using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial
{
    /// <summary>
    /// Dispensador infinito: mientras el objeto es "fuente", al agarrarlo con la mano deja una copia
    /// idéntica en su lugar y deja de ser fuente. Lo usan las fichas del cofre y los conectores FK.
    /// </summary>
    [RequireComponent(typeof(XRBaseInteractable))]
    public class RepuestoFuente : MonoBehaviour
    {
        [SerializeField] bool esFuente = true;

        XRBaseInteractable interactable;
        Transform padre;
        Vector3 posicion;
        Quaternion rotacion;

        public bool EsFuente => esFuente;

        /// <summary>Se dispara cuando la fuente es retirada por la mano (ya hay una copia en su lugar).</summary>
        public event Action Retirada;

        void Awake()
        {
            interactable = GetComponent<XRBaseInteractable>();
            padre = transform.parent;
            posicion = transform.localPosition;
            rotacion = transform.localRotation;
        }

        void OnEnable() => interactable.selectEntered.AddListener(OnAgarrado);

        void OnDisable() => interactable.selectEntered.RemoveListener(OnAgarrado);

        void OnAgarrado(SelectEnterEventArgs args)
        {
            if (!esFuente || args.interactorObject is XRSocketInteractor)
                return;

            var pos = padre != null ? padre.TransformPoint(posicion) : posicion;
            var rot = padre != null ? padre.rotation * rotacion : rotacion;
            var copia = Instantiate(gameObject, pos, rot, padre);
            copia.name = name;

            esFuente = false;
            Retirada?.Invoke();
        }
    }
}
