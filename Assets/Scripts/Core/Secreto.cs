using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial
{
    /// <summary>
    /// Easter egg: un cristal escondido que premia explorar. Se recoge apuntándolo y apretando el botón de agarre
    /// (o agarrándolo con la mano). Al recogerlo suena, vibra y muestra una pista útil y un dato curioso
    /// sobre una placa; el resumen de la sala cuenta cuántos se encontraron.
    /// </summary>
    /// <remarks>
    /// Hereda del interactuable en vez de escuchar su evento: un listener agregado en Awake a un componente
    /// creado en tiempo de juego se perdía en el editor.
    /// </remarks>
    [RequireComponent(typeof(Collider))]
    public class Secreto : XRSimpleInteractable
    {
        [Tooltip("Corta las líneas a mano (la placa no ajusta el texto).")]
        [SerializeField, TextArea(2, 4)] string pista;
        [SerializeField, TextArea(2, 4)] string dato;
        [SerializeField] AudioClip sonido;
        [Tooltip("Segundos que la placa queda a la vista.")]
        [SerializeField] float duracionPlaca = 12f;
        [SerializeField] Color color = new Color(0.91f, 0.76f, 0.42f);

        public bool Recogido { get; private set; }

        public static int Total => FindObjectsByType<Secreto>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        public static int Recogidos => FindObjectsByType<Secreto>(FindObjectsInactive.Include, FindObjectsSortMode.None).Count(s => s.Recogido);

        Vector3 posicionBase;
        float fase;
        TextMeshPro placa;

        protected override void Awake()
        {
            int capa = LayerMask.NameToLayer(InfoAlApuntar.Capa);
            if (capa >= 0)
                gameObject.layer = capa;
            base.Awake();
            posicionBase = transform.position;
            fase = UnityEngine.Random.value * 10f;
        }

        void Update()
        {
            if (Recogido)
                return;
            // Gira y flota despacio: se nota al mirarlo, pero no llama la atención desde lejos.
            transform.Rotate(0f, 40f * Time.deltaTime, 0f, Space.World);
            transform.position = posicionBase + Vector3.up * (Mathf.Sin(Time.time * 1.6f + fase) * 0.03f);
        }

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            if (Recogido)
                return;
            Recogido = true;
            if (sonido != null)
                AudioSource.PlayClipAtPoint(sonido, transform.position);
            if (args.interactorObject is XRBaseInputInteractor mano)
                mano.SendHapticImpulse(0.4f, 0.2f);

            var texto = $"SECRETO {Recogidos} DE {Total}\n<size=55%><color=#4FE3F5>Pista:</color> <color=#E8F4FF>{pista}</color>\n" +
                        $"<color=#4FE3F5>¿Sabías que…?</color> <color=#E8F4FF>{dato}</color></size>";
            placa = Etiqueta.Crear(texto, null, posicionBase + Vector3.up * 0.45f, color, 1.3f, 0.45f, 1.2f, mirarJugador: true, placa: true);
            Destroy(placa.gameObject, duracionPlaca);

            foreach (var r in GetComponentsInChildren<Renderer>())
                r.enabled = false;
            foreach (var c in GetComponentsInChildren<Collider>())
                c.enabled = false;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (placa != null)
                Destroy(placa.gameObject);
        }
    }
}
