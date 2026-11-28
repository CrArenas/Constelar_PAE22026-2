using System;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Una tabla del reto. Está completa cuando todos sus sockets tienen ficha:
    /// entonces se enciende su tótem y aparece su estrella en la cúpula. Arriba lleva su nombre y,
    /// sobre cada hueco, el nombre de la columna.
    /// </summary>
    public class TablaReto : MonoBehaviour
    {
        [SerializeField] string nombreTabla;
        [SerializeField] GameObject estrella;
        [SerializeField] Renderer[] totem;
        [SerializeField, ColorUsage(false, true)] Color colorTotem = new Color(0.2f, 0.9f, 1f) * 3f;
        [SerializeField] AudioClip sonidoCompleta;
        [Header("Rótulos")]
        [Tooltip("Punto al que miran los rótulos de las columnas (el centro del escenario).")]
        [SerializeField] Transform centro;
        [SerializeField] Color colorNombre = new Color(0.91f, 0.76f, 0.42f);
        [SerializeField] Color colorColumnas = new Color(0.75f, 0.95f, 1f);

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
            CrearRotulos();
        }

        void CrearRotulos()
        {
            var limites = new Bounds(transform.position, Vector3.zero);
            foreach (var r in GetComponentsInChildren<Renderer>())
                limites.Encapsulate(r.bounds);
            Etiqueta.Crear(nombreTabla, transform, new Vector3(limites.center.x, limites.max.y + 0.25f, limites.center.z),
                colorNombre, 1.6f, 0.35f, 3f, mirarJugador: true, placa: true);

            // Cada rótulo de columna ocupa el espacio entre su hueco y el vecino, para no taparse entre sí.
            float separacion = sockets.Length > 1 ? Vector3.Distance(sockets[0].transform.position, sockets[1].transform.position) : 0.3f;
            foreach (var s in sockets)
            {
                var frente = Vector3.ProjectOnPlane(centro.position - s.transform.position, Vector3.up).normalized;
                s.CrearRotulo(frente, separacion * 0.95f, colorColumnas);
            }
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
