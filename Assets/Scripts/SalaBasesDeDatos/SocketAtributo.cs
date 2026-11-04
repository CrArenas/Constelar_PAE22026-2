using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Hueco de una columna: solo acepta (y solo previsualiza) fichas de su tipo de dato.
    /// </summary>
    public class SocketAtributo : XRSocketInteractor
    {
        [Header("Reto")]
        [SerializeField] TipoDato tipoEsperado;
        [SerializeField] Renderer indicador;
        [SerializeField] Color colorError = new Color(1f, 0.15f, 0.1f);
        [SerializeField] AudioClip sonidoAcierto;
        [SerializeField] AudioClip sonidoError;

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        Coroutine destello;

        public TipoDato TipoEsperado => tipoEsperado;

        public bool Acepta(FichaAtributo ficha) => ficha != null && ficha.Tipo == tipoEsperado;

        public override bool CanHover(IXRHoverInteractable interactable) =>
            base.CanHover(interactable) && Acepta(interactable.transform.GetComponent<FichaAtributo>());

        public override bool CanSelect(IXRSelectInteractable interactable) =>
            base.CanSelect(interactable) && Acepta(interactable.transform.GetComponent<FichaAtributo>());

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            Reproducir(sonidoAcierto);
        }

        /// <summary>Se rechazó una ficha de otro tipo en este hueco.</summary>
        public event System.Action Rechazo;

        public void MostrarError()
        {
            Rechazo?.Invoke();
            Reproducir(sonidoError);
            if (indicador == null)
                return;
            if (destello != null)
                StopCoroutine(destello);
            destello = StartCoroutine(Destello());
        }

        IEnumerator Destello()
        {
            var mpb = new MaterialPropertyBlock();
            mpb.SetColor(BaseColorId, colorError);
            mpb.SetColor(EmissionId, colorError * 2f);
            indicador.SetPropertyBlock(mpb);
            yield return new WaitForSeconds(0.4f);
            indicador.SetPropertyBlock(null);
            destello = null;
        }

        void Reproducir(AudioClip clip)
        {
            if (clip != null)
                AudioSource.PlayClipAtPoint(clip, transform.position);
        }
    }
}
