using System.Collections;
using System.Linq;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Orden de la sala: reto → Fase 1 (tablas) → Fase 2 (relaciones) → Fase 3 (cierre y resumen).
    /// Cada fase empieza cuando el jugador presiona el botón del panel. Durante el juego guía al jugador:
    /// resalta lo que puede agarrar y, mientras sostiene algo, a dónde llevarlo. Si conecta mal una relación,
    /// parpadea, lo lleva al centro de la sala y le explica la corrección en el panel.
    /// </summary>
    public class FlujoSala : MonoBehaviour
    {
        enum Fase { Intro, Tablas, Relaciones, Correccion, Cierre }

        [Header("Escena")]
        [SerializeField] PanelInstruccion panel;
        [SerializeField] RetoRelaciones relaciones;
        [SerializeField] InventarioCofre inventario;
        [SerializeField] Celebracion celebracion;
        [SerializeField] GuiaEspacial guia;
        [SerializeField] Transform puntoCofre;
        [SerializeField] Transform puntoTablas;
        [Tooltip("Entrada de la sala: al cambiar de fase el jugador parpadea y reaparece aquí, mirando al escenario.")]
        [SerializeField] Transform puntoInicio;
        [Tooltip("Centro de la sala: tras una relación equivocada el jugador parpadea y reaparece aquí, mirando a las tablas.")]
        [SerializeField] Transform puntoCentro;
        [SerializeField] string escenaLobby = "SampleScene";
        [Header("Paneles")]
        [SerializeField] FaseInstruccion introReto;
        [SerializeField] FaseInstruccion faseTablas;
        [SerializeField] FaseInstruccion faseRelaciones;
        [Tooltip("Admite {tiempo}, {fichas}, {relaciones}, {secretos} y {logro} en el texto de «Qué vas a hacer».")]
        [SerializeField] FaseInstruccion cierre;
        [Header("Correcciones de la Fase 2")]
        [Tooltip("Admiten {origen} (tabla de donde salió el conector) y {destino} (tabla donde se soltó) en todos los textos.")]
        [SerializeField] FaseInstruccion correccionMuchosAMuchos;
        [SerializeField] FaseInstruccion correccionAlReves;
        [SerializeField] FaseInstruccion correccionSinRelacion;
        [Tooltip("Tiempo para ver caer el puente roto antes del parpadeo.")]
        [SerializeField] float esperaCorreccion = 1.2f;
        [Tooltip("Espera tras llegar a la sala (deja terminar el fundido de entrada).")]
        [SerializeField] float esperaInicial = 1f;

        Fase fase = Fase.Intro;
        TablaReto[] tablas;
        XRInteractionManager manager;
        float inicioJuego;
        int erroresFichas;
        int erroresRelaciones;

        void Start()
        {
            tablas = FindObjectsByType<TablaReto>(FindObjectsSortMode.None);
            foreach (var t in tablas)
                t.CambioEstado += _ => RevisarTablas();
            foreach (var s in FindObjectsByType<SocketAtributo>(FindObjectsSortMode.None))
                s.Rechazo += () => erroresFichas++;
            relaciones.Fallo += (error, origen, destino) => StartCoroutine(Corregir(error, origen, destino));
            relaciones.Completado += () => StartCoroutine(Cerrar());
            inventario.Cambio += ActualizarGuia;

            // Las fichas y clavijas que salen de los dispensadores se registran en tiempo de juego.
            manager = FindAnyObjectByType<XRInteractionManager>();
            manager.interactableRegistered += args => Observar(args.interactableObject);
            foreach (var i in FindObjectsByType<XRBaseInteractable>(FindObjectsSortMode.None))
                Observar(i);

            inventario.Permitir(false);
            Permitir<ClavijaFK>(false);
            ActualizarGuia();
            StartCoroutine(Iniciar());
        }

        IEnumerator Iniciar()
        {
            yield return new WaitForSeconds(esperaInicial);
            panel.Mostrar(introReto, () => panel.Mostrar(faseTablas, EmpezarFaseTablas));
        }

        void EmpezarFaseTablas()
        {
            fase = Fase.Tablas;
            inicioJuego = Time.time;
            inventario.Permitir(true);
            ActualizarGuia();
            RevisarTablas();
        }

        void RevisarTablas()
        {
            if (fase != Fase.Tablas || !tablas.All(t => t.Completada))
                return;
            fase = Fase.Intro;
            // Las tablas ya están bien: las fichas quedan fijas para que no se desarmen en la Fase 2.
            inventario.Permitir(false);
            ActualizarGuia();
            StartCoroutine(Parpadear(puntoInicio, () => panel.Mostrar(faseRelaciones, EmpezarFaseRelaciones)));
        }

        /// <summary>Parpadeo: funde a negro, lleva al jugador a <paramref name="destino"/> mirando hacia su frente y vuelve a abrir.</summary>
        IEnumerator Parpadear(Transform destino, System.Action alAparecer)
        {
            var origen = FindAnyObjectByType<XROrigin>();
            var cam = Camera.main;
            var fader = cam != null ? cam.GetComponent<ScreenFader>() : null;
            if (fader != null)
                yield return fader.FadeOut(0.3f);

            var cc = origen.GetComponent<CharacterController>();
            if (cc != null)
                cc.enabled = false;
            origen.MatchOriginUpCameraForward(Vector3.up, destino.forward);
            origen.MoveCameraToWorldLocation(destino.position + Vector3.up * origen.CameraInOriginSpaceHeight);
            if (cc != null)
                cc.enabled = true;

            yield return new WaitForSeconds(0.15f);
            alAparecer();
            if (fader != null)
                yield return fader.FadeIn(0.4f);
        }

        void EmpezarFaseRelaciones()
        {
            fase = Fase.Relaciones;
            Permitir<ClavijaFK>(true);
            ActualizarGuia();
        }

        IEnumerator Corregir(RetoRelaciones.Error error, TablaReto origen, TablaReto destino)
        {
            erroresRelaciones++;
            // Un segundo conector soltado mal mientras ya se prepara una corrección cuenta, pero no repite el parpadeo.
            if (fase == Fase.Correccion)
                yield break;
            fase = Fase.Correccion;
            Permitir<ClavijaFK>(false);
            ActualizarGuia();
            yield return new WaitForSeconds(esperaCorreccion);

            var plantilla = error switch
            {
                RetoRelaciones.Error.MuchosAMuchos => correccionMuchosAMuchos,
                RetoRelaciones.Error.AlReves => correccionAlReves,
                _ => correccionSinRelacion
            };
            var correccion = Instantiate(plantilla);
            string Rellenar(string texto) => texto
                .Replace("{origen}", origen.NombreTabla)
                .Replace("{destino}", destino.NombreTabla);
            correccion.titulo = Rellenar(plantilla.titulo);
            correccion.queHacer = Rellenar(plantilla.queHacer);
            correccion.analogia = Rellenar(plantilla.analogia);
            correccion.enBasesDeDatos = Rellenar(plantilla.enBasesDeDatos);

            yield return Parpadear(puntoCentro, () => panel.Mostrar(correccion, EmpezarFaseRelaciones));
        }

        IEnumerator Cerrar()
        {
            fase = Fase.Cierre;
            Permitir<ClavijaFK>(false);
            ActualizarGuia();
            yield return Parpadear(puntoInicio, () => { });
            yield return celebracion.Iniciar();

            var resumen = Instantiate(cierre);
            var t = Time.time - inicioJuego;
            resumen.queHacer = cierre.queHacer
                .Replace("{tiempo}", $"{(int)(t / 60)} min {(int)(t % 60):00} s")
                .Replace("{fichas}", erroresFichas.ToString())
                .Replace("{relaciones}", erroresRelaciones.ToString())
                .Replace("{secretos}", $"{Secreto.Recogidos} de {Secreto.Total}")
                .Replace("{logro}", Secreto.Total > 0 && Secreto.Recogidos == Secreto.Total
                    ? "¡Logro desbloqueado: Explorador estelar! Encontraste todos los secretos."
                    : "Aún quedan cristales escondidos en la sala: explórala la próxima vez.");
            panel.Mostrar(resumen, () => StartCoroutine(CambioEscena.Ir(escenaLobby)));
        }

        /// <summary>
        /// Resalta lo que toca hacer ahora: con las manos vacías, lo que se puede agarrar (y el faro indica
        /// dónde está); con algo en la mano, los lugares donde se suelta.
        /// </summary>
        void ActualizarGuia()
        {
            bool sosteniendoFicha = EnLaMano<FichaAtributo>();
            bool sosteniendoClavija = EnLaMano<ClavijaFK>();

            foreach (var f in FindObjectsByType<FichaAtributo>(FindObjectsSortMode.None))
                Resaltar(f, fase == Fase.Tablas && !sosteniendoFicha && inventario.EnCofre(f));
            foreach (var s in FindObjectsByType<SocketAtributo>(FindObjectsSortMode.None))
                Resaltar(s, fase == Fase.Tablas && sosteniendoFicha && !s.hasSelection);
            foreach (var c in FindObjectsByType<ClavijaFK>(FindObjectsSortMode.None))
                Resaltar(c, fase == Fase.Relaciones && !sosteniendoClavija && c.GetComponent<RepuestoFuente>().EsFuente);
            foreach (var c in FindObjectsByType<ConectorPK>(FindObjectsSortMode.None))
                Resaltar(c, fase == Fase.Relaciones && sosteniendoClavija);

            if (fase == Fase.Tablas && !sosteniendoFicha)
                guia.Senalar(puntoCofre.position);
            else if (fase == Fase.Relaciones && !sosteniendoClavija)
                guia.Senalar(puntoTablas.position);
            else
                guia.Ocultar();
        }

        void Observar(IXRInteractable interactable)
        {
            if (interactable is not XRBaseInteractable b)
                return;
            if (b.GetComponent<FichaAtributo>() == null && b.GetComponent<ClavijaFK>() == null)
                return;
            b.selectEntered.AddListener(_ => ActualizarGuia());
            b.selectExited.AddListener(_ => ActualizarGuia());
        }

        static bool EnLaMano<T>() where T : Component =>
            FindObjectsByType<T>(FindObjectsSortMode.None).Any(c =>
            {
                var g = c.GetComponent<XRGrabInteractable>();
                return g.isSelected && !(g.firstInteractorSelecting is XRSocketInteractor);
            });

        static void Resaltar(Component c, bool activo)
        {
            var r = c.GetComponent<Resaltable>();
            if (r != null)
                r.Activo = activo;
        }

        static void Permitir<T>(bool permitir) where T : Component
        {
            foreach (var c in FindObjectsByType<T>(FindObjectsSortMode.None))
                c.GetComponent<BloqueoAgarre>().Permitido = permitir;
        }
    }
}
