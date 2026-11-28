using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Hueco de una columna: solo acepta (y solo previsualiza) fichas de su tipo de dato.
    /// Encima lleva un rótulo con el nombre de la columna y su tipo.
    /// </summary>
    public class SocketAtributo : XRSocketInteractor
    {
        [Header("Reto")]
        [SerializeField] TipoDato tipoEsperado;
        [Tooltip("Nombre de la columna, p. ej. id_libro o fecha_prestamo. Se muestra encima del hueco.")]
        [SerializeField] string nombreColumna;
        [SerializeField] Renderer indicador;
        [SerializeField] Color colorError = new Color(1f, 0.15f, 0.1f);
        [SerializeField] AudioClip sonidoAcierto;
        [SerializeField] AudioClip sonidoError;

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        Coroutine destello;

        public TipoDato TipoEsperado => tipoEsperado;

        /// <summary>
        /// Pone encima del hueco el nombre de la columna y su tipo, siempre de cara al jugador.
        /// Va por delante de los barrotes (hacia <paramref name="frente"/>) para que no lo tapen los separadores.
        /// </summary>
        public void CrearRotulo(Vector3 frente, float ancho, Color color)
        {
            Etiqueta.Crear($"{nombreColumna}\n<size=70%>{tipoEsperado}</size>", transform.parent,
                transform.position + Vector3.up * 0.16f + frente * 0.5f, color, ancho, 0.16f, 0.6f, mirarJugador: true, placa: true);
        }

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
