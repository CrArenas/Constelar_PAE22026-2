using System.Collections;
using System.Linq;
using TeatroCelestial.BasesDeDatos;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial.Demo
{
    /// <summary>
    /// Recorrido automático para grabar un video de demostración: lobby → portal → reto → Fase 1 → Fase 2
    /// (con un error y su corrección) → secretos → cierre → portal de regreso. Mueve la cámara como lo haría
    /// el jugador y simula agarres y conexiones con las mismas llamadas que usa XRI.
    /// Se crea desde el editor en Play (no está en ninguna escena); <see cref="Terminado"/> avisa al final.
    /// </summary>
    public class RecorridoAutomatico : MonoBehaviour
    {
        public static bool Terminado { get; private set; }

        /// <summary>Paso actual. También se escribe en Temp/recorrido_estado.txt para seguirlo desde fuera.</summary>
        public static string Paso
        {
            get => paso;
            private set
            {
                paso = value;
                System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "../Temp/recorrido_estado.txt"),
                    $"{value} t={Time.time:F1}");
            }
        }
        static string paso = "";

        const float Altura = 1.65f;
        XROrigin origen;
        Transform cabeza;
        XRInteractionManager manager;
        NearFarInteractor mano;
        PanelInstruccion panel;

        public static void Iniciar()
        {
            Terminado = false;
            var go = new GameObject("Recorrido automático");
            DontDestroyOnLoad(go);
            go.AddComponent<RecorridoAutomatico>();
        }

        IEnumerator Start()
        {
            yield return Lobby();
            yield return Sala();
            yield return Regreso();
            Terminado = true;
            Paso = "fin";
            Destroy(gameObject);
        }

        // ───────────────────────── Escenas ─────────────────────────

        IEnumerator Lobby()
        {
            Paso = "lobby";
            yield return Preparar("SampleScene");
            yield return Mirar(new Vector3(2.2f, 1.6f + Altura, 2.5f), new Vector3(2f, 4.5f, -10f), 0f);
            yield return LeerPanel(6f);
            // Paseo: el planetario, el título y los portales.
            yield return Mirar(new Vector3(2.2f, 1.6f + Altura, 4.5f), new Vector3(0f, 6.5f, -22f), 3f);
            yield return new WaitForSeconds(1.5f);
            yield return Mirar(new Vector3(4f, 1.6f + Altura, 1f), new Vector3(18.5f, 6f, -19.4f), 3f);
            yield return new WaitForSeconds(1f);

            // Corte al frente del portal rojo y avance a través de él.
            var sup = GameObject.Find("Portal 1 - Rojo").transform.Find("Superficie");
            var frente = -sup.forward;
            if (Vector3.Dot(frente, -sup.position) < 0f)
                frente = -frente;
            frente = Vector3.ProjectOnPlane(frente, Vector3.up).normalized;
            float suelo = Suelo(sup.position + frente * 3f);
            var destino = new Vector3(sup.position.x, suelo + Altura, sup.position.z);
            yield return Fundido(() => Colocar(destino + frente * 8f, destino));
            yield return Mirar(destino + frente * 3f, destino, 4f);
            yield return new WaitForSeconds(1.5f);
            Paso = "cruzando portal";
            yield return Mirar(destino - frente * 0.3f, destino - frente * 2f, 2f);
            yield return EsperarEscena("Sala_BasesDeDatos");
        }

        IEnumerator Sala()
        {
            Paso = "sala";
            yield return Preparar("Sala_BasesDeDatos");
            var flujo = FindAnyObjectByType<FlujoSala>();
            var inicio = GameObject.Find("PuntoInicio").transform.position;
            Colocar(inicio + Vector3.up * Altura, new Vector3(0f, 1.6f, 0f));
            yield return LeerPanel(7f); // El reto
            yield return LeerPanel(7f); // Fase 1

            // ── Fase 1 ──
            Paso = "fase 1";
            var cofre = FindAnyObjectByType<InventarioCofre>().transform.position;
            var vista = new Vector3(0f, 0.5f + Altura, 2.4f);
            yield return Mirar(vista, new Vector3(0f, 0.9f, -1.6f), 3f);
            var sockets = FindObjectsByType<TablaReto>(FindObjectsSortMode.None)
                .OrderBy(t => t.transform.position.x)
                .SelectMany(t => t.GetComponentsInChildren<SocketAtributo>()).ToList();

            // Primera ficha: de cerca, con su explicación y un intento en el hueco equivocado.
            var primero = sockets[0];
            var equivocado = sockets.First(s => s.TipoEsperado != primero.TipoEsperado);
            var ficha = FichaEnCofre(primero.TipoEsperado);
            yield return Mirar(cofre + new Vector3(0.9f, Altura, 1.1f), cofre + Vector3.up * 0.5f, 2f);
            Agarrar(ficha);
            yield return Volar(ficha, ficha.transform.position + Vector3.up * 0.35f, 0.6f);
            yield return new WaitForSeconds(4f);
            yield return Mirar(Hacia(equivocado.transform.position, 1.6f), equivocado.transform.position, 1.5f);
            yield return Volar(ficha, equivocado.transform.position + Vector3.up * 0.05f, 1.2f);
            equivocado.MostrarError();
            yield return Volar(ficha, equivocado.transform.position + Vector3.up * 0.3f + (vista - equivocado.transform.position).normalized * 0.3f, 0.4f);
            yield return new WaitForSeconds(1f);
            yield return Mirar(Hacia(primero.transform.position, 1.6f), primero.transform.position, 1.5f);
            yield return Encajar(ficha, primero, 1.2f);
            yield return new WaitForSeconds(1f);

            yield return Mirar(vista, new Vector3(0f, 0.9f, -1.6f), 1.5f);
            for (int i = 1; i < sockets.Count; i++)
            {
                var s = sockets[i];
                FichaAtributo f = null;
                for (float t = 0f; f == null && t < 2f; t += Time.deltaTime)
                {
                    f = FichaEnCofre(s.TipoEsperado);
                    yield return null;
                }
                Agarrar(f);
                yield return Encajar(f, s, i < 4 ? 1f : 0.55f);
                yield return new WaitForSeconds(i < 4 ? 0.4f : 0.15f);
            }
            Paso = "tablas completas";
            yield return new WaitForSeconds(2f);
            yield return LeerPanel(7f); // Fase 2

            // ── Fase 2 ──
            Paso = "fase 2";
            var reto = FindAnyObjectByType<RetoRelaciones>();
            var vista2 = new Vector3(0f, 0.5f + Altura, 2.2f);
            yield return Mirar(vista2, new Vector3(0f, 1.2f, -2f), 3f);
            // Un error: LIBRO directo a AUTOR (la relación N:M).
            yield return Conectar(reto, "LIBRO", "AUTOR");
            yield return LeerPanel(9f); // Corrección
            yield return Mirar(vista2, new Vector3(0f, 1.2f, -2f), 2f);
            yield return Conectar(reto, "PRESTAMO", "USUARIO");
            yield return new WaitForSeconds(1f);
            yield return Conectar(reto, "PRESTAMO", "LIBRO");
            yield return new WaitForSeconds(1f);
            yield return Conectar(reto, "LIBRO_AUTOR", "LIBRO");
            yield return new WaitForSeconds(1f);

            // Apuntar un puente para ver qué relación es.
            var info = FindObjectsByType<InfoAlApuntar>(FindObjectsSortMode.None).First();
            var medio = info.colliders.Select(c => c.bounds.center).Aggregate(Vector3.zero, (a, b) => a + b) / info.colliders.Count;
            var desdeCentro = Vector3.ProjectOnPlane(medio, Vector3.up) * 0.5f;
            desdeCentro.y = Suelo(desdeCentro) + Altura;
            yield return Mirar(desdeCentro, medio + Vector3.up * 0.2f, 2f);
            manager.HoverEnter((IXRHoverInteractor)mano, (IXRHoverInteractable)info);
            yield return new WaitForSeconds(6f);
            manager.HoverExit((IXRHoverInteractor)mano, (IXRHoverInteractable)info);

            // ── Secretos ──
            Paso = "secretos";
            foreach (var secreto in FindObjectsByType<Secreto>(FindObjectsSortMode.None).OrderBy(s => s.name))
            {
                var p = secreto.transform.position;
                var haciaCentro = Vector3.ProjectOnPlane(-p, Vector3.up).normalized;
                var desde = p + haciaCentro * 1.1f;
                desde.y = Suelo(new Vector3(desde.x, p.y, desde.z)) + Altura;
                yield return Fundido(() => Colocar(desde, p));
                yield return Mirar(desde, p, 0.5f);
                yield return new WaitForSeconds(1f);
                manager.SelectEnter((IXRSelectInteractor)mano, (IXRSelectInteractable)secreto);
                manager.SelectExit((IXRSelectInteractor)mano, (IXRSelectInteractable)secreto);
                yield return Mirar(desde, p + Vector3.up * 0.45f, 0.8f);
                yield return new WaitForSeconds(5f);
            }

            // Última relación → cierre.
            Paso = "cierre";
            yield return Fundido(() => Colocar(vista2, new Vector3(0f, 1.2f, -2f)));
            yield return Conectar(reto, "LIBRO_AUTOR", "AUTOR");
            yield return new WaitForSeconds(1f);
            // La sala reubica al jugador, abre el telón y muestra el resumen.
            yield return EsperarPanel();
            yield return Mirar(cabeza.position, new Vector3(0f, 16f, -3.8f), 3f); // la constelación completa
            yield return new WaitForSeconds(2f);
            yield return Mirar(cabeza.position, panel.transform.position, 2f);
            yield return new WaitForSeconds(9f);
        }

        IEnumerator Regreso()
        {
            Paso = "regreso";
            var portal = GameObject.Find("Portal Regreso Lobby").transform.position;
            var destino = new Vector3(portal.x, Altura, portal.z);
            yield return Mirar(cabeza.position, destino, 2f);
            yield return Mirar(destino + Vector3.back * 2.5f, destino, 4f);
            yield return new WaitForSeconds(1.5f);
            yield return Mirar(destino + Vector3.forward * 0.1f, destino + Vector3.forward * 2f, 1.5f);
            yield return EsperarEscena("SampleScene");
            yield return Preparar("SampleScene");
            yield return Mirar(new Vector3(2.2f, 1.6f + Altura, 6f), new Vector3(0f, 6.5f, -22f), 0f);
            yield return new WaitForSeconds(3f);
            var fader = cabeza.GetComponent<ScreenFader>();
            if (fader != null)
                yield return fader.FadeOut(1.5f);
            yield return new WaitForSeconds(0.5f);
        }

        // ───────────────────────── Utilidades ─────────────────────────

        readonly System.Collections.Generic.List<GameObject> ocultos = new();

        // El simulador reactiva los tooltips de los controles cuando aparecen: se mantienen apagados cada cuadro.
        void LateUpdate()
        {
            foreach (var go in ocultos)
                if (go != null && go.activeSelf)
                    go.SetActive(false);
        }

        IEnumerator Preparar(string escena)
        {
            while (SceneManager.GetActiveScene().name != escena)
                yield return null;
            yield return null;
            origen = FindAnyObjectByType<XROrigin>();
            cabeza = origen.Camera.transform;
            manager = FindAnyObjectByType<XRInteractionManager>();
            mano = FindObjectsByType<NearFarInteractor>(FindObjectsSortMode.None).First(n => n.isActiveAndEnabled);
            panel = FindAnyObjectByType<PanelInstruccion>(FindObjectsInactive.Include);

            // El recorrido mueve al jugador: sin locomoción, gravedad ni colisiones del cuerpo.
            var cc = origen.GetComponent<CharacterController>();
            if (cc != null)
                cc.enabled = false;
            var locomocion = origen.transform.Find("Locomotion");
            if (locomocion != null)
                locomocion.gameObject.SetActive(false);
            // Fuera de cuadro: controles, rayos, ayudas del simulador.
            foreach (var r in origen.GetComponentsInChildren<Renderer>(true))
                if (!r.transform.IsChildOf(cabeza))
                    r.enabled = false;
            foreach (var c in origen.GetComponentsInChildren<Canvas>(true))
                c.enabled = false;
            ocultos.Clear();
            foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name.StartsWith("Affordance Callouts") || t.name == "Lazy Tooltip")
                    ocultos.Add(t.gameObject);
            // Los visuales de rayo reactivan su LineRenderer cada cuadro: se apagan los componentes.
            foreach (var b in origen.GetComponentsInChildren<Behaviour>(true))
                if (b.GetType().Name.Contains("LineVisual") || b.GetType().Name.Contains("CurveVisual"))
                    b.enabled = false;
            foreach (var r in origen.GetComponentsInChildren<LineRenderer>(true))
                r.enabled = false;
            foreach (var nombre in new[] { "XR Interaction Simulator UI", "XR Interaction Simulator" })
            {
                var sim = GameObject.Find(nombre);
                if (sim != null)
                    foreach (var c in sim.GetComponentsInChildren<Canvas>(true))
                        c.gameObject.SetActive(false);
            }
        }

        IEnumerator EsperarEscena(string escena)
        {
            while (SceneManager.GetActiveScene().name != escena)
                yield return null;
        }

        /// <summary>Pone la cabeza en <paramref name="pos"/> mirando a <paramref name="objetivo"/> (con inclinación).</summary>
        void Colocar(Vector3 pos, Vector3 objetivo)
        {
            var dir = objetivo - pos;
            var plano = Vector3.ProjectOnPlane(dir, Vector3.up);
            if (plano.sqrMagnitude < 1e-4f)
                plano = cabeza.forward;
            origen.MatchOriginUpCameraForward(Vector3.up, plano.normalized);
            origen.MoveCameraToWorldLocation(pos);
            float inclinacion = -Mathf.Atan2(dir.y, plano.magnitude) * Mathf.Rad2Deg;
            origen.transform.RotateAround(cabeza.position, cabeza.right, inclinacion);
        }

        void Mirar(Vector3 pos, Vector3 objetivo) => Colocar(pos, objetivo);

        /// <summary>Lleva la cabeza de donde está a <paramref name="pos"/>, girando suave hacia <paramref name="objetivo"/>.</summary>
        IEnumerator Mirar(Vector3 pos, Vector3 objetivo, float duracion)
        {
            var p0 = cabeza.position;
            var m0 = cabeza.position + cabeza.forward * Vector3.Distance(cabeza.position, objetivo);
            for (float t = 0f; t < duracion; t += Time.deltaTime)
            {
                // Al cruzar un portal la escena se descarga a mitad del movimiento.
                if (origen == null)
                    yield break;
                float k = Mathf.SmoothStep(0f, 1f, t / duracion);
                Colocar(Vector3.Lerp(p0, pos, k), Vector3.Lerp(m0, objetivo, Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, t / duracion * 1.4f))));
                yield return null;
            }
            if (origen != null)
                Colocar(pos, objetivo);
        }

        IEnumerator Fundido(System.Action enNegro)
        {
            var fader = cabeza.GetComponent<ScreenFader>();
            if (fader != null)
                yield return fader.FadeOut(0.35f);
            enNegro();
            yield return new WaitForSeconds(0.1f);
            if (fader != null)
                yield return fader.FadeIn(0.4f);
        }

        static Vector3 Hacia(Vector3 objetivo, float distancia)
        {
            var desde = Vector3.ProjectOnPlane(objetivo, Vector3.up).normalized;
            var p = objetivo + desde * distancia;
            p.y = Suelo(p) + Altura;
            return p;
        }

        static float Suelo(Vector3 p)
        {
            if (Physics.Raycast(new Vector3(p.x, p.y + 1.2f, p.z), Vector3.down, out var hit, 30f, ~LayerMask.GetMask("Ignore Raycast", "Informativo"), QueryTriggerInteraction.Ignore))
                return hit.point.y;
            return 0f;
        }

        IEnumerator EsperarPanel()
        {
            while (!(panel.gameObject.activeSelf && panel.GetComponent<CanvasGroup>().interactable))
                yield return null;
        }

        /// <summary>Espera a que aparezca el panel, lo deja leer y presiona su botón.</summary>
        IEnumerator LeerPanel(float segundos)
        {
            yield return EsperarPanel();
            yield return new WaitForSeconds(segundos);
            panel.GetComponentInChildren<Button>().onClick.Invoke();
            yield return new WaitForSeconds(0.6f);
        }

        static FichaAtributo FichaEnCofre(TipoDato tipo) =>
            FindObjectsByType<FichaAtributo>(FindObjectsSortMode.None).FirstOrDefault(f =>
                f.Tipo == tipo && !f.GetComponent<XRGrabInteractable>().isSelected && f.GetComponent<Rigidbody>().constraints == RigidbodyConstraints.FreezeAll);

        /// <summary>Lo que pasa al tomar la ficha con la mano: sale del cofre y muestra su explicación.</summary>
        void Agarrar(FichaAtributo f)
        {
            var g = f.GetComponent<XRGrabInteractable>();
            f.GetComponent<Rigidbody>().isKinematic = true;
            g.selectEntered.Invoke(new SelectEnterEventArgs { interactorObject = mano, interactableObject = g });
        }

        IEnumerator Volar(FichaAtributo f, Vector3 destino, float duracion)
        {
            var t0 = f.transform.position;
            for (float t = 0f; t < duracion; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / duracion);
                var p = Vector3.Lerp(t0, destino, k);
                p.y += Mathf.Sin(k * Mathf.PI) * 0.25f;
                f.transform.position = p;
                yield return null;
            }
            f.transform.position = destino;
        }

        IEnumerator Encajar(FichaAtributo f, SocketAtributo s, float duracion)
        {
            yield return Volar(f, s.transform.position, duracion);
            var g = f.GetComponent<XRGrabInteractable>();
            g.selectExited.Invoke(new SelectExitEventArgs { interactorObject = mano, interactableObject = g });
            // El hueco puede haberla tomado solo al llegar.
            if (!g.isSelected)
            {
                f.GetComponent<Rigidbody>().isKinematic = false;
                manager.SelectEnter((IXRSelectInteractor)s, (IXRSelectInteractable)g);
            }
        }

        /// <summary>Lleva una copia del conector FK de <paramref name="fk"/> al PK de <paramref name="pk"/> y prueba la relación.</summary>
        IEnumerator Conectar(RetoRelaciones reto, string fk, string pk)
        {
            var clavija = FindObjectsByType<ClavijaFK>(FindObjectsSortMode.None)
                .First(c => c.TablaOrigen.NombreTabla == fk && c.GetComponent<RepuestoFuente>().EsFuente);
            var conector = FindObjectsByType<ConectorPK>(FindObjectsSortMode.None).First(c => c.Tabla.NombreTabla == pk);
            var copia = Instantiate(clavija.gameObject, clavija.transform.position, clavija.transform.rotation).GetComponent<ClavijaFK>();
            copia.GetComponent<RepuestoFuente>().enabled = false;
            var cable = copia.GetComponent<LineRenderer>();
            cable.enabled = true;
            var hasta = conector.attachTransform != null ? conector.attachTransform.position : conector.transform.position;
            var desde = copia.transform.position;
            for (float t = 0f; t < 1.4f; t += Time.deltaTime)
            {
                // Al llegar, el conector PK toma la clavija solo y prueba la relación (la destruye).
                if (copia == null)
                    yield break;
                float k = Mathf.SmoothStep(0f, 1f, t / 1.4f);
                var p = Vector3.Lerp(desde, hasta, k);
                p.y += Mathf.Sin(k * Mathf.PI) * 0.4f;
                copia.transform.position = p;
                PuenteLuz.DibujarArco(cable, copia.PuntoAncla, p, 0.15f);
                yield return null;
            }
            if (copia != null)
                reto.Intentar(copia, conector);
        }
    }
}
