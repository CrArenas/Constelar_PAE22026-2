using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace TeatroCelestial
{
    /// <summary>
    /// Muestra una placa con información mientras el jugador apunta al objeto con el rayo (o lo toca con la mano).
    /// Los colisionadores del objeto van en la capa <see cref="Capa"/>: el rayo los detecta, pero no chocan con
    /// el jugador ni con nada más.
    /// </summary>
    /// <remarks>
    /// Hereda del interactuable en vez de escuchar su evento: un listener agregado en Awake a un componente
    /// creado en tiempo de juego se perdía en el editor.
    /// </remarks>
    public class InfoAlApuntar : XRSimpleInteractable
    {
        public const string Capa = "Informativo";

        [Header("Placa")]
        [SerializeField, TextArea] string texto;
        [Tooltip("Dónde aparece la placa, relativo a este objeto.")]
        [SerializeField] Vector3 posicionLocal = new Vector3(0f, 0.25f, 0f);
        [SerializeField] Color color = new Color(0.91f, 0.76f, 0.42f);
        [SerializeField] Vector2 tamano = new Vector2(0.9f, 0.26f);
        [SerializeField] float letraMaxima = 0.9f;

        TextMeshPro placa;

        /// <summary>Para objetos creados en tiempo de juego: fija el texto y el punto (mundo) donde sale la placa.</summary>
        public void Configurar(string nuevoTexto, Vector3 posicionMundo)
        {
            texto = nuevoTexto;
            posicionLocal = transform.InverseTransformPoint(posicionMundo);
        }

        protected override void Awake()
        {
            // Antes de base.Awake, que recoge los colisionadores hijos.
            int capa = LayerMask.NameToLayer(Capa);
            if (capa >= 0)
                foreach (var c in GetComponentsInChildren<Collider>())
                    c.gameObject.layer = capa;
            base.Awake();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (placa != null)
                Destroy(placa.gameObject);
        }

        protected override void OnHoverEntered(HoverEnterEventArgs args)
        {
            base.OnHoverEntered(args);
            if (placa == null)
                placa = Etiqueta.Crear(texto, transform, transform.TransformPoint(posicionLocal), color,
                    tamano.x, tamano.y, letraMaxima, mirarJugador: true, placa: true);
            placa.gameObject.SetActive(true);
        }

        protected override void OnHoverExited(HoverExitEventArgs args)
        {
            base.OnHoverExited(args);
            // Puede apuntarlo más de una mano: la placa se va cuando ya nadie lo hace.
            if (!isHovered && placa != null)
                placa.gameObject.SetActive(false);
        }
    }
}
