using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TeatroCelestial.BasesDeDatos;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial.Demo
{
    /// <summary>
    /// Recorrido automático para grabar el video de demostración como lo vive un jugador: camina por el
    /// lobby hasta el portal, cruza, lee los paneles, arma las tablas ficha por ficha, conecta las relaciones
    /// (con un error y su corrección), apunta a un puente, recorre la sala buscando los cinco secretos,
    /// cierra el reto y vuelve al lobby por el portal dorado.
    ///
    /// La cabeza se mueve con suavizado (sin cortes): el recorrido fija a dónde ir y a dónde mirar y
    /// <see cref="LateUpdate"/> lleva la cámara hasta ahí. Así también se anulan los parpadeos con los que
    /// la sala reubica al jugador entre fases; solo queda el fundido real al cruzar un portal.
    /// Se crea desde el editor en Play (no está en ninguna escena); <see cref="Terminado"/> avisa al final.
    /// </summary>
    [DefaultExecutionOrder(-50)]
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
        const float Velocidad = 1.3f;
        const float RadioPasillo = 5.35f;
        /// <summary>Dónde queda lo que el jugador sostiene, respecto de la cabeza.</summary>
        static readonly Vector3 ManoLocal = new(0.12f, -0.2f, 0.62f);

        XROrigin origen;
        Transform cabeza;
        XRInteractionManager manager;
        NearFarInteractor mano;
        PanelInstruccion panel;
        readonly List<GameObject> ocultos = new();

        // Cuerpo: lo que pide el recorrido y lo que muestra la cámara, suavizado.
        bool controlando;
        Vector3 objetivo, cabezaPos, velCabeza;
        float velAltura, yaw, elevacion, velYaw, velElevacion;
        Func<Vector3> mirada;
        Vector3 rumbo = Vector3.forward;

        // Lo que vuela entre el mundo y la mano.
        Transform volando;
        XRGrabInteractable volandoAgarre;
        Func<Vector3> vueloDesde, vueloHasta;
        float vueloK, vueloArco;

        // Fundido de la cámara: se apaga en la sala para que los parpadeos entre fases no se vean.
        GameObject cortina;
        ScreenFader fader;
        AudioClip sonidoFundido;
        static readonly FieldInfo CampoSonido = typeof(ScreenFader).GetField("sonidoFundido", BindingFlags.Instance | BindingFlags.NonPublic);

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

        // ───────────────────────── Lobby ─────────────────────────

        IEnumerator Lobby()
        {
            Paso = "lobby";
            yield return Preparar("SampleScene");
            yield return LeerPanel(8f);

            // Mirar alrededor: el título, la cúpula y los portales.
            var titulo = GameObject.Find("Titulo Constelar").transform.position;
            yield return MirarDurante(() => titulo, 3.5f);
            yield return MirarDurante(() => new Vector3(-14f, 5f, -19f), 3f);
            var sup = GameObject.Find("Portal 1 - Rojo").transform.Find("Superficie");
            yield return MirarDurante(() => sup.position, 3f);

            // Caminar hasta el portal rojo, detenerse a ver la sala del otro lado y cruzar.
            var frente = Vector3.ProjectOnPlane(new Vector3(2.17f, 0f, -10.54f) - sup.position, Vector3.up).normalized;
            Paso = "caminando al portal";
            yield return Caminar(new[] { new Vector3(2.2f, 0f, -2.6f), new Vector3(7.5f, 0f, -6.5f), sup.position + frente * 7f });
            yield return Caminar(new[] { sup.position + frente * 2.8f }, () => sup.position, 0.9f);
            yield return Esperar(2.5f);
            Paso = "cruzando portal";
            yield return Caminar(new[] { sup.position - frente * 1.5f }, () => sup.position - frente * 4f, 1f);
            yield return EsperarEscena("Sala_BasesDeDatos");
        }

        // ───────────────────────── Sala ─────────────────────────

        IEnumerator Sala()
        {
            Paso = "sala";
            yield return Preparar("Sala_BasesDeDatos");
            yield return Esperar(0.8f);
            OcultarFundido(true);
            yield return LeerPanel(9f); // El reto
            yield return LeerPanel(9f); // Fase 1

            // Entrar al escenario por la abertura, entre el atril y el globo.
            yield return Caminar(new[] { new Vector3(1f, 0f, 6.2f), new Vector3(1f, 0f, 4.4f), new Vector3(1f, 0f, 3f) });
            yield return FaseTablas();
            yield return LeerPanel(10f); // Fase 2
            var reto = FindAnyObjectByType<RetoRelaciones>();
            yield return FaseRelaciones(reto);
            yield return ApuntarPuente();
            yield return BuscarSecretos();

            // Última relación: cierra el reto.
            Paso = "cierre";
            yield return Conexion(reto, "LIBRO_AUTOR", "AUTOR");
            yield return Esperar(1.2f);
            yield return MirarDurante(() => new Vector3(0f, 2.2f, -5.7f), 2.5f); // se abre el telón
            yield return MirarDurante(() => new Vector3(0f, 15f, -3f), 4f);      // la constelación en la cúpula
            yield return LeerPanel(12f, presionar: false);
        }

        IEnumerator FaseTablas()
        {
            Paso = "fase 1";
            var vistos = new HashSet<TipoDato>();
            bool primera = true;
            foreach (var tabla in FindObjectsByType<TablaReto>(FindObjectsSortMode.None).OrderBy(t => t.transform.position.x))
            {
                var centroTabla = tabla.transform.position + Vector3.up * 0.9f;
                var lugar = Plano(tabla.transform.position) * 0.47f;
                yield return Caminar(Rodear(lugar), () => centroTabla);
                yield return Esperar(0.6f);

                var sockets = tabla.GetComponentsInChildren<SocketAtributo>();
                foreach (var s in sockets)
                {
                    if (s.hasSelection)
                        continue;
                    FichaAtributo f = null;
                    for (float t = 0f; f == null && t < 3f; t += Time.deltaTime)
                    {
                        f = FichaEnCofre(s.TipoEsperado);
                        yield return null;
                    }
                    if (f == null)
                        continue;

                    // Apuntar a la ficha en el cofre y traerla a la mano.
                    var enCofre = f.transform.position;
                    yield return MirarDurante(() => enCofre, 1f);
                    Agarrar(f);
                    yield return Volar(f.transform, () => enCofre, Mano, 0.6f, 0.15f);
                    mirada = () => centroTabla;
                    yield return Esperar(vistos.Add(s.TipoEsperado) ? 4f : 0.5f);

                    if (primera)
                    {
                        // Un intento en el hueco equivocado: rechaza la ficha y marca el error.
                        primera = false;
                        var equivocado = sockets.FirstOrDefault(o => !o.hasSelection && o.TipoEsperado != s.TipoEsperado);
                        if (equivocado != null)
                        {
                            var pe = equivocado.transform.position;
                            yield return MirarDurante(() => pe, 0.8f);
                            yield return Volar(f.transform, Mano, () => pe + Vector3.up * 0.05f, 0.8f, 0.1f);
                            equivocado.MostrarError();
                            yield return Esperar(1.2f);
                            yield return Volar(f.transform, () => pe + Vector3.up * 0.05f, Mano, 0.6f, 0.1f);
                            yield return Esperar(0.4f);
                        }
                    }

                    var ps = s.transform.position;
                    yield return MirarDurante(() => ps, 0.8f);
                    yield return Volar(f.transform, Mano, () => ps, 0.7f, 0.1f);
                    Soltar(f, s);
                    yield return Esperar(0.35f);
                }
            }
            Paso = "tablas completas";
            // La sala reubica al jugador y muestra la Fase 2 delante: mirar al frente, a la altura de los ojos.
            var frente = cabezaPos + Plano(cabeza.forward).normalized * 3f;
            mirada = () => frente;
        }

        IEnumerator FaseRelaciones(RetoRelaciones reto)
        {
            Paso = "fase 2";
            // Un error: LIBRO directo a AUTOR (la relación N:M); la sala lo explica en el panel.
            yield return Conexion(reto, "LIBRO", "AUTOR");
            yield return Esperar(1f);
            var frente = cabezaPos + Plano(cabeza.forward).normalized * 3f;
            mirada = () => frente;
            yield return LeerPanel(12f);
            yield return Conexion(reto, "PRESTAMO", "USUARIO");
            yield return Esperar(1.2f);
            yield return Conexion(reto, "PRESTAMO", "LIBRO");
            yield return Esperar(1.2f);
            yield return Conexion(reto, "LIBRO_AUTOR", "LIBRO");
            yield return Esperar(1.2f);
        }

        IEnumerator ApuntarPuente()
        {
            Paso = "puente";
            var info = FindObjectsByType<InfoAlApuntar>(FindObjectsSortMode.None).First();
            var medio = info.colliders.Select(c => c.bounds.center).Aggregate(Vector3.zero, (a, b) => a + b) / info.colliders.Count;
            yield return Caminar(Rodear(Plano(medio) * 0.5f), () => medio);
            yield return MirarDurante(() => medio + Vector3.up * 0.2f, 1f);
            manager.HoverEnter((IXRHoverInteractor)mano, (IXRHoverInteractable)info);
            yield return Esperar(7f);
            // XRI puede haber terminado el hover por su cuenta (el puente no es un objetivo del rayo).
            if (info.isHovered)
                manager.HoverExit((IXRHoverInteractor)mano, (IXRHoverInteractable)info);
        }

        IEnumerator BuscarSecretos()
        {
            Paso = "secretos";
            var secretos = FindObjectsByType<Secreto>(FindObjectsSortMode.None).ToDictionary(s => s.name.Split(' ')[1]);

            // Salir del escenario por la abertura frente a la entrada.
            yield return Caminar(Rodear(Polar(75f, 1.9f)).Concat(new[] { new Vector3(1f, 0f, 3f), new Vector3(1f, 0f, 4.4f), Polar(80f, RadioPasillo) }));

            // Lado izquierdo: Codd y, subiendo las gradas, Puente.
            yield return Caminar(Arco(80f, 186f, RadioPasillo));
            yield return Recoger(secretos["1"]);
            yield return Caminar(Arco(186f, 228f, RadioPasillo).Append(Polar(228f, 7.3f)));
            yield return Recoger(secretos["3"]);
            yield return Caminar(new[] { Polar(228f, RadioPasillo) }.Concat(Arco(228f, 80f, RadioPasillo)).Concat(Arco(80f, 22.2f, RadioPasillo)).Append(Polar(22.2f, 7.3f)));

            // Lado derecho: SEQUEL arriba en las gradas, Chen y Boole junto al escenario.
            yield return Recoger(secretos["4"]);
            yield return Caminar(new[] { Polar(22.2f, RadioPasillo) }.Concat(Arco(22.2f, -26.6f, RadioPasillo)));
            yield return Recoger(secretos["2"]);
            yield return Caminar(Arco(-26.6f, -52f, RadioPasillo));
            yield return Recoger(secretos["5"]);

            // De vuelta al escenario.
            var lugar = Polar(-34f, 1.35f);
            yield return Caminar(Arco(-52f, 80f, RadioPasillo).Concat(new[] { new Vector3(1f, 0f, 4.4f), new Vector3(1f, 0f, 3f), Polar(60f, 1.9f) })
                .Concat(Arco(60f, -34f, 1.9f)).Append(lugar));
        }

        IEnumerator Recoger(Secreto secreto)
        {
            var p = secreto.transform.position;
            yield return MirarDurante(() => p, 1.4f);
            manager.SelectEnter((IXRSelectInteractor)mano, (IXRSelectInteractable)secreto);
            manager.SelectExit((IXRSelectInteractor)mano, (IXRSelectInteractable)secreto);
            yield return MirarDurante(() => p + Vector3.up * 0.45f, 7f);
        }

        // ───────────────────────── Regreso ─────────────────────────

        IEnumerator Regreso()
        {
            Paso = "regreso";
            var portal = GameObject.Find("Portal Regreso Lobby").transform.position;
            var centro = portal + Vector3.up * 1.5f;
            yield return Caminar(Rodear(Polar(65f, 1.9f)).Concat(new[] { new Vector3(1f, 0f, 3f), new Vector3(1f, 0f, 4.6f), new Vector3(0.8f, 0f, 6.5f) }));
            yield return Caminar(new[] { new Vector3(0f, 0f, portal.z - 2.6f) }, () => centro, 0.9f);
            yield return Esperar(2.5f);
            OcultarFundido(false);
            Paso = "cruzando portal";
            yield return Caminar(new[] { new Vector3(0f, 0f, portal.z + 1.5f) }, () => centro + Vector3.forward * 4f, 1f);
            yield return EsperarEscena("SampleScene");
            yield return Preparar("SampleScene");
            yield return Esperar(1f);
            var titulo = GameObject.Find("Titulo Constelar").transform.position;
            yield return MirarDurante(() => titulo, 4f);
            yield return MirarDurante(() => new Vector3(2.17f, 7f, -10.54f), 2f);
            if (fader != null)
                yield return fader.FadeOut(2f);
            yield return Esperar(0.5f);
        }

        // ───────────────────────── Cuerpo y mirada ─────────────────────────

        void LateUpdate()
        {
            foreach (var go in ocultos)
                if (go != null && go.activeSelf)
                    go.SetActive(false);
            if (!controlando || origen == null)
                return;

            // La sala vuelve a activar el CharacterController tras cada parpadeo.
            var cc = origen.GetComponent<CharacterController>();
            if (cc != null && cc.enabled)
                cc.enabled = false;

            float dt = Time.deltaTime;
            var plano = Vector3.SmoothDamp(Plano(cabezaPos), Plano(objetivo), ref velCabeza, 0.22f, 3f, dt);
            float y = Mathf.SmoothDamp(cabezaPos.y, objetivo.y, ref velAltura, 0.3f, 4f, dt);
            cabezaPos = new Vector3(plano.x, y, plano.z);

            var dir = (mirada?.Invoke() ?? cabezaPos + rumbo) - cabezaPos;
            if (dir.sqrMagnitude > 1e-4f)
            {
                float yawDeseado = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                float elevDeseada = Mathf.Clamp(Mathf.Atan2(dir.y, Plano(dir).magnitude) * Mathf.Rad2Deg, -60f, 60f);
                yaw = Mathf.SmoothDampAngle(yaw, yawDeseado, ref velYaw, 0.55f, 100f, dt);
                elevacion = Mathf.SmoothDampAngle(elevacion, elevDeseada, ref velElevacion, 0.6f, 70f, dt);
            }
            Colocar(cabezaPos, Quaternion.Euler(-elevacion, yaw, 0f) * Vector3.forward);

            if (volando != null)
            {
                // Un hueco que la toma por su cuenta manda sobre la ficha.
                if (volandoAgarre != null && volandoAgarre.isSelected)
                    volando = null;
                else
                {
                    float k = Mathf.SmoothStep(0f, 1f, vueloK);
                    volando.position = Vector3.Lerp(vueloDesde(), vueloHasta(), k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * vueloArco);
                }
            }
        }

        void Colocar(Vector3 pos, Vector3 dir)
        {
            var plano = Plano(dir);
            origen.MatchOriginUpCameraForward(Vector3.up, plano.normalized);
            origen.MoveCameraToWorldLocation(pos);
            float inclinacion = -Mathf.Atan2(dir.y, plano.magnitude) * Mathf.Rad2Deg;
            origen.transform.RotateAround(cabeza.position, cabeza.right, inclinacion);
        }

        /// <summary>Camina por los puntos (solo cuenta su x,z; la altura la da el suelo) a paso constante.</summary>
        IEnumerator Caminar(IEnumerable<Vector3> puntos, Func<Vector3> mirarA = null, float velocidad = Velocidad)
        {
            var actual = Plano(objetivo);
            float suelo = objetivo.y - Altura;
            foreach (var p in puntos)
            {
                var destino = Plano(p);
                while ((destino - actual).sqrMagnitude > 1e-4f)
                {
                    if (origen == null)
                        yield break;
                    rumbo = (destino - actual).normalized;
                    actual = Vector3.MoveTowards(actual, destino, velocidad * Time.deltaTime);
                    suelo = Suelo(actual, suelo);
                    objetivo = new Vector3(actual.x, suelo + Altura, actual.z);
                    var adelante = objetivo + rumbo * 3f + Vector3.down * 0.45f;
                    mirada = mirarA ?? (() => adelante);
                    yield return null;
                }
            }
            // Esperar a que el cuerpo termine de llegar.
            for (float t = 0f; t < 0.5f && origen != null; t += Time.deltaTime)
                yield return null;
        }

        IEnumerator MirarDurante(Func<Vector3> punto, float segundos)
        {
            mirada = punto;
            yield return Esperar(segundos);
        }

        static IEnumerator Esperar(float segundos)
        {
            yield return new WaitForSeconds(segundos);
        }

        /// <summary>Puntos para ir a <paramref name="destino"/> rodeando el cofre del centro, por el arco más corto.</summary>
        IEnumerable<Vector3> Rodear(Vector3 destino)
        {
            float r = Mathf.Max(1.35f, Plano(destino).magnitude);
            float a0 = Angulo(objetivo), a1 = Angulo(destino);
            return Arco(a0, a0 + Mathf.DeltaAngle(a0, a1), r).Append(destino);
        }

        static IEnumerable<Vector3> Arco(float desde, float hasta, float r)
        {
            int pasos = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(hasta - desde) / 8f));
            for (int i = 0; i <= pasos; i++)
                yield return Polar(Mathf.Lerp(desde, hasta, (float)i / pasos), r);
        }

        static Vector3 Polar(float grados, float r) =>
            new(r * Mathf.Cos(grados * Mathf.Deg2Rad), 0f, r * Mathf.Sin(grados * Mathf.Deg2Rad));

        static float Angulo(Vector3 p) => Mathf.Atan2(p.z, p.x) * Mathf.Rad2Deg;

        static Vector3 Plano(Vector3 v) => new(v.x, 0f, v.z);

        static float Suelo(Vector3 p, float previo)
        {
            if (Physics.Raycast(new Vector3(p.x, previo + 1f, p.z), Vector3.down, out var hit, 5f,
                    ~LayerMask.GetMask("Ignore Raycast", "Informativo", "UI"), QueryTriggerInteraction.Ignore))
                return hit.point.y;
            return previo;
        }

        // ───────────────────────── Escena ─────────────────────────

        IEnumerator Preparar(string escena)
        {
            controlando = false;
            yield return EsperarEscena(escena);
            yield return null;
            origen = FindAnyObjectByType<XROrigin>();
            cabeza = origen.Camera.transform;
            manager = FindAnyObjectByType<XRInteractionManager>();
            mano = FindObjectsByType<NearFarInteractor>(FindObjectsSortMode.None).FirstOrDefault(n => n.isActiveAndEnabled);
            panel = FindAnyObjectByType<PanelInstruccion>(FindObjectsInactive.Include);
            fader = cabeza.GetComponent<ScreenFader>();
            cortina = cabeza.Find("Fade Quad")?.gameObject;
            sonidoFundido = fader != null ? (AudioClip)CampoSonido.GetValue(fader) : null;

            // Sin cambio de modalidad: si el simulador alterna entre controles y manos, apaga el
            // interactor con el que se recogen los secretos.
            var modalidad = FindAnyObjectByType<XRInputModalityManager>();
            if (modalidad != null)
                modalidad.enabled = false;
            // El recorrido mueve al jugador: sin locomoción, gravedad ni colisiones del cuerpo.
            var locomocion = origen.transform.Find("Locomotion");
            if (locomocion != null)
                locomocion.gameObject.SetActive(false);
            // Fuera de cuadro: controles, rayos y ayudas del simulador.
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

            // Tomar el control desde donde está la cámara, sin saltos.
            cabezaPos = cabeza.position;
            float suelo = Suelo(cabezaPos, cabezaPos.y - Altura);
            cabezaPos.y = suelo + Altura;
            objetivo = cabezaPos;
            velCabeza = Vector3.zero;
            velAltura = velYaw = velElevacion = 0f;
            rumbo = Plano(cabeza.forward).normalized;
            yaw = Mathf.Atan2(rumbo.x, rumbo.z) * Mathf.Rad2Deg;
            elevacion = 0f;
            var frente = cabezaPos + rumbo * 3f;
            mirada = () => frente;
            controlando = true;
        }

        /// <summary>En la sala, los parpadeos entre fases no se ven ni se oyen; al cruzar un portal sí.</summary>
        void OcultarFundido(bool ocultar)
        {
            if (cortina != null)
                cortina.SetActive(!ocultar);
            if (fader != null)
                CampoSonido.SetValue(fader, ocultar ? null : sonidoFundido);
        }

        static IEnumerator EsperarEscena(string escena)
        {
            while (SceneManager.GetActiveScene().name != escena)
                yield return null;
        }

        IEnumerator EsperarPanel()
        {
            while (!(panel.gameObject.activeSelf && panel.GetComponent<CanvasGroup>().interactable))
                yield return null;
        }

        /// <summary>Espera el panel, lo mira, lo deja leer y presiona su botón.</summary>
        IEnumerator LeerPanel(float segundos, bool presionar = true)
        {
            yield return EsperarPanel();
            mirada = () => panel.transform.position;
            yield return Esperar(segundos);
            if (!presionar)
                yield break;
            panel.GetComponentInChildren<Button>().onClick.Invoke();
            yield return Esperar(0.8f);
        }

        // ───────────────────────── Interacciones ─────────────────────────

        Vector3 Mano() => cabeza.TransformPoint(ManoLocal);

        IEnumerator Volar(Transform t, Func<Vector3> desde, Func<Vector3> hasta, float duracion, float arco)
        {
            volando = t;
            volandoAgarre = t.GetComponent<XRGrabInteractable>();
            vueloDesde = desde;
            vueloHasta = hasta;
            vueloArco = arco;
            for (vueloK = 0f; vueloK < 1f && volando == t; vueloK += Time.deltaTime / duracion)
                yield return null;
            vueloK = 1f;
        }

        static FichaAtributo FichaEnCofre(TipoDato tipo) =>
            FindObjectsByType<FichaAtributo>(FindObjectsSortMode.None).FirstOrDefault(f =>
                f.Tipo == tipo && !f.GetComponent<XRGrabInteractable>().isSelected && f.GetComponent<Rigidbody>().constraints == RigidbodyConstraints.FreezeAll);

        /// <summary>Lo que pasa al tomar la ficha: sale del cofre y muestra su explicación.</summary>
        void Agarrar(FichaAtributo f)
        {
            var g = f.GetComponent<XRGrabInteractable>();
            f.GetComponent<Rigidbody>().isKinematic = true;
            g.selectEntered.Invoke(new SelectEnterEventArgs { interactorObject = mano, interactableObject = g });
        }

        void Soltar(FichaAtributo f, SocketAtributo s)
        {
            volando = null;
            var g = f.GetComponent<XRGrabInteractable>();
            g.selectExited.Invoke(new SelectExitEventArgs { interactorObject = mano, interactableObject = g });
            // El hueco puede haberla tomado solo al llegar.
            if (!g.isSelected)
            {
                f.GetComponent<Rigidbody>().isKinematic = false;
                manager.SelectEnter((IXRSelectInteractor)s, (IXRSelectInteractable)g);
            }
        }

        /// <summary>
        /// Se acerca a las dos tablas, apunta al conector FK de <paramref name="fk"/> y lleva una copia,
        /// tendiendo el cable, hasta el PK de <paramref name="pk"/>; la mirada sigue al conector.
        /// </summary>
        IEnumerator Conexion(RetoRelaciones reto, string fk, string pk)
        {
            var clavija = FindObjectsByType<ClavijaFK>(FindObjectsSortMode.None)
                .First(c => c.TablaOrigen.NombreTabla == fk && c.GetComponent<RepuestoFuente>().EsFuente);
            var conector = FindObjectsByType<ConectorPK>(FindObjectsSortMode.None).First(c => c.Tabla.NombreTabla == pk);
            var medio = (Plano(clavija.TablaOrigen.transform.position) + Plano(conector.Tabla.transform.position)) * 0.5f;
            yield return Caminar(Rodear(medio.normalized * 1.35f), () => medio + Vector3.up * 1f);

            var origenClavija = clavija.transform.position;
            yield return MirarDurante(() => origenClavija, 1f);

            var copia = Instantiate(clavija.gameObject, clavija.transform.position, clavija.transform.rotation).GetComponent<ClavijaFK>();
            copia.GetComponent<RepuestoFuente>().enabled = false;
            var cable = copia.GetComponent<LineRenderer>();
            cable.enabled = true;
            var hasta = conector.attachTransform != null ? conector.attachTransform.position : conector.transform.position;
            var seguido = origenClavija;
            mirada = () => seguido;
            const float duracion = 2f;
            for (float t = 0f; t < duracion; t += Time.deltaTime)
            {
                // Al llegar, el conector PK toma la clavija solo y prueba la relación (la destruye).
                if (copia == null)
                    break;
                float k = Mathf.SmoothStep(0f, 1f, t / duracion);
                var p = Vector3.Lerp(origenClavija, hasta, k);
                p.y += Mathf.Sin(k * Mathf.PI) * 0.5f;
                copia.transform.position = p;
                seguido = p;
                PuenteLuz.DibujarArco(cable, copia.PuntoAncla, p, 0.15f);
                yield return null;
            }
            if (copia != null)
                reto.Intentar(copia, conector);
            seguido = (origenClavija + hasta) * 0.5f + Vector3.up * 0.3f;
        }
    }
}
