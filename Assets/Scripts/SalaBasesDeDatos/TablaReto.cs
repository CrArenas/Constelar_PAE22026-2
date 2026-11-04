using System;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Una tabla del reto. Está completa cuando todos sus sockets tienen ficha:
    /// entonces se enciende su tótem y aparece su estrella en la cúpula.
    /// </summary>
    public class TablaReto : MonoBehaviour
    {
        [SerializeField] string nombreTabla;
        [SerializeField] GameObject estrella;
        [SerializeField] Renderer[] totem;
        [SerializeField, ColorUsage(false, true)] Color colorTotem = new Color(0.2f, 0.9f, 1f) * 3f;
        [SerializeField] AudioClip sonidoCompleta;

        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        SocketAtributo[] sockets;

        public string NombreTabla => nombreTabla;
        public bool Completada { get; private set; }
        public event Action<TablaReto> CambioEstado;

        void Awake()
        {
            sockets = GetComponentsInChildren<SocketAtributo>();
            if (estrella != null)
                estrella.SetActive(false);
        }

        void OnEnable()
        {
            foreach (var s in sockets)
            {
                s.selectEntered.AddListener(OnEntra);
                s.selectExited.AddListener(OnSale);
            }
        }

        void OnDisable()
        {
            foreach (var s in sockets)
            {
                s.selectEntered.RemoveListener(OnEntra);
                s.selectExited.RemoveListener(OnSale);
            }
        }

        void OnEntra(SelectEnterEventArgs _) => Evaluar();

        void OnSale(SelectExitEventArgs _) => Evaluar();

        void Evaluar()
        {
            bool completa = sockets.Length > 0 && sockets.All(s => s.hasSelection);
            if (completa == Completada)
                return;

            Completada = completa;
            EncenderTotem(completa);
            if (estrella != null)
            {
                estrella.SetActive(completa);
                if (completa)
                    StartCoroutine(Animaciones.Aparecer(estrella.transform));
            }
            if (completa && sonidoCompleta != null)
                AudioSource.PlayClipAtPoint(sonidoCompleta, transform.position);
            CambioEstado?.Invoke(this);
        }

        void EncenderTotem(bool on)
        {
            foreach (var r in totem)
            {
                var m = r.material;
                m.EnableKeyword("_EMISSION");
                m.SetColor(EmissionId, on ? colorTotem : Color.black);
            }
        }
    }
}
