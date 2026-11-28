using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TeatroCelestial
{
    /// <summary>
    /// Panel en el espacio (world-space) que aparece frente al jugador con la explicación de una fase.
    /// Se cierra con el botón, que el jugador presiona con el rayo del control (gatillo) o tocándolo con la mano.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class PanelInstruccion : MonoBehaviour
    {
        [SerializeField] TMP_Text etiqueta;
        [SerializeField] TMP_Text titulo;
        [SerializeField] Image imagen;
        [SerializeField] TMP_Text encabezadoQueHacer;
        [SerializeField] TMP_Text queHacer;
        [SerializeField] TMP_Text encabezadoAnalogia;
        [SerializeField] TMP_Text analogia;
        [SerializeField] TMP_Text encabezadoBasesDeDatos;
        [SerializeField] TMP_Text enBasesDeDatos;
        [SerializeField] Button boton;
        [SerializeField] TMP_Text textoBoton;
        [SerializeField] float distancia = 1.6f;
        [Tooltip("Distancia mínima si hay un obstáculo delante del jugador.")]
        [SerializeField] float distanciaMinima = 0.7f;
        [Tooltip("Radio del barrido que busca obstáculos (aprox. medio ancho del panel a la distancia normal).")]
        [SerializeField] float radioDespeje = 0.35f;
        [SerializeField] float duracionTransicion = 0.35f;
        [SerializeField] AudioClip sonidoBoton;

        CanvasGroup grupo;
        Action alContinuar;
        FaseInstruccion ultima;
        Vector3 escalaBase;

        void Awake()
        {
            grupo = GetComponent<CanvasGroup>();
            escalaBase = transform.localScale;
            boton.onClick.AddListener(Continuar);
            Ocultar(inmediato: true);
        }

        /// <param name="textoBoton">Reemplaza el texto del botón de la fase (p. ej. «Cerrar» al reabrirla).</param>
        public void Mostrar(FaseInstruccion fase, Action continuar, string textoBoton = null)
        {
            alContinuar = continuar;
            ultima = fase;
            etiqueta.text = fase.etiqueta;
            titulo.text = fase.titulo;
            encabezadoQueHacer.text = fase.encabezadoQueHacer;
            queHacer.text = fase.queHacer;
            encabezadoAnalogia.text = fase.encabezadoAnalogia;
            analogia.text = fase.analogia;
            encabezadoBasesDeDatos.text = fase.encabezadoBasesDeDatos;
            enBasesDeDatos.text = fase.enBasesDeDatos;
            this.textoBoton.text = textoBoton ?? fase.textoBoton;
            imagen.sprite = fase.imagen;
            imagen.enabled = fase.imagen != null;

            ColocarFrenteAlJugador();
            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(Transicion(1f));
        }

        /// <summary>Deja <paramref name="fase"/> como la explicación que <see cref="Reabrir"/> muestra, sin abrirla.</summary>
        public void Recordar(FaseInstruccion fase) => ultima = fase;

        /// <summary>
        /// Vuelve a mostrar la última explicación frente al jugador, solo para leerla: el botón la cierra
        /// sin avanzar el flujo. No hace nada si el panel ya está a la vista.
        /// </summary>
        public void Reabrir()
        {
            if (gameObject.activeSelf || ultima == null)
                return;
            Mostrar(ultima, null, "Cerrar");
        }

        void ColocarFrenteAlJugador()
        {
            var cam = Camera.main;
            if (cam == null)
                return;
            var head = cam.transform;
            var adelante = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (adelante.sqrMagnitude < 1e-4f)
                adelante = Vector3.ProjectOnPlane(head.up, Vector3.up);
            adelante.Normalize();

            // Si algo (una estantería, una pared) está más cerca que la distancia normal, el panel se acerca
            // para quedar delante del obstáculo y se encoge en la misma proporción: se ve del mismo tamaño.
            float d = distancia;
            if (Physics.SphereCast(head.position, radioDespeje, adelante, out var hit, distancia, ~LayerMask.GetMask("Ignore Raycast", "UI"), QueryTriggerInteraction.Ignore))
                d = Mathf.Max(distanciaMinima, hit.distance - 0.1f);

            transform.position = head.position + adelante * d;
            transform.rotation = Quaternion.LookRotation(adelante, Vector3.up);
            transform.localScale = escalaBase * (d / distancia);
        }

        void Continuar()
        {
            if (!grupo.interactable)
                return;
            if (sonidoBoton != null)
                AudioSource.PlayClipAtPoint(sonidoBoton, boton.transform.position, 0.8f);
            var callback = alContinuar;
            alContinuar = null;
            Ocultar(inmediato: false);
            callback?.Invoke();
        }

        void Ocultar(bool inmediato)
        {
            grupo.interactable = false;
            grupo.blocksRaycasts = false;
            if (inmediato)
            {
                grupo.alpha = 0f;
                gameObject.SetActive(false);
                return;
            }
            StopAllCoroutines();
            StartCoroutine(Transicion(0f));
        }

        IEnumerator Transicion(float objetivo)
        {
            float inicio = grupo.alpha;
            for (float t = 0f; t < duracionTransicion; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / duracionTransicion);
                grupo.alpha = Mathf.Lerp(inicio, objetivo, k);
                yield return null;
            }
            grupo.alpha = objetivo;
            bool visible = objetivo > 0.5f;
            grupo.interactable = visible;
            grupo.blocksRaycasts = visible;
            if (!visible)
                gameObject.SetActive(false);
        }
    }
}
