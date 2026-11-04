using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// El cofre guarda una ficha por cada tipo de dato que todavía falta encajar, con un contador de
    /// huecos pendientes. La ficha que se agarra sale del cofre; la siguiente de su tipo aparece cuando
    /// esa se encaja (si aún quedan huecos). Una ficha que queda suelta vuelve al cofre tras unos segundos.
    /// </summary>
    public class InventarioCofre : MonoBehaviour
    {
        [Serializable]
        class Ranura
        {
            public TipoDato tipo;
            public FichaAtributo ficha;
            [NonSerialized] public GameObject plantilla;
            [NonSerialized] public Transform padre;
            [NonSerialized] public Vector3 posicion;
            [NonSerialized] public Quaternion rotacion;
            [NonSerialized] public TextMeshPro contador;
        }

        [SerializeField] Ranura[] ranuras;
        [SerializeField] float esperaRetorno = 2f;
        [SerializeField] Color colorContador = new Color(0.91f, 0.76f, 0.42f);

        SocketAtributo[] sockets;
        bool permitido;

        /// <summary>Cambió lo que hay en el cofre (para refrescar la guía).</summary>
        public event Action Cambio;

        void Awake()
        {
            sockets = FindObjectsByType<SocketAtributo>(FindObjectsSortMode.None);
            foreach (var r in ranuras)
            {
                r.padre = r.ficha.transform.parent;
                r.posicion = r.ficha.transform.position;
                r.rotacion = r.ficha.transform.rotation;
                // Plantilla inactiva para reponer fichas sin que corra su Awake.
                r.ficha.gameObject.SetActive(false);
                r.plantilla = Instantiate(r.ficha.gameObject, transform);
                r.plantilla.name = r.ficha.name;
                r.ficha.gameObject.SetActive(true);
                r.contador = CrearContador(r.posicion + Vector3.up * 0.1f);
                Preparar(r.ficha);
            }
            foreach (var s in sockets)
            {
                s.selectEntered.AddListener(_ => Recalcular());
                s.selectExited.AddListener(_ => Recalcular());
            }
        }

        void Start() => Recalcular();

        TextMeshPro CrearContador(Vector3 posicion)
        {
            var go = new GameObject("Contador");
            go.transform.SetParent(transform, true);
            go.transform.position = posicion;
            go.AddComponent<MirarJugador>();
            var t = go.AddComponent<TextMeshPro>();
            t.fontSize = 0.7f;
            t.fontStyle = FontStyles.Bold;
            t.alignment = TextAlignmentOptions.Center;
            t.color = colorContador;
            t.outlineWidth = 0.25f;
            t.outlineColor = new Color32(11, 20, 48, 255);
            t.rectTransform.sizeDelta = new Vector2(0.3f, 0.15f);
            return t;
        }

        /// <summary>Habilita o bloquea agarrar fichas (incluidas las que se repongan después).</summary>
        public void Permitir(bool valor)
        {
            permitido = valor;
            foreach (var f in FindObjectsByType<FichaAtributo>(FindObjectsSortMode.None))
                f.GetComponent<BloqueoAgarre>().Permitido = valor;
        }

        public bool EnCofre(FichaAtributo f) => f != null && ranuras.Any(r => r.ficha == f);

        void Preparar(FichaAtributo f)
        {
            f.GetComponent<BloqueoAgarre>().Permitido = permitido;
            var g = f.GetComponent<XRGrabInteractable>();
            g.selectEntered.AddListener(args => OnAgarrada(f, args));
            g.selectExited.AddListener(args => OnSoltada(f, args));
        }

        void OnAgarrada(FichaAtributo f, SelectEnterEventArgs args)
        {
            if (args.interactorObject is XRSocketInteractor)
                return;
            foreach (var r in ranuras.Where(r => r.ficha == f))
                r.ficha = null;
            Recalcular();
        }

        void OnSoltada(FichaAtributo f, SelectExitEventArgs args)
        {
            if (args.interactorObject is XRSocketInteractor)
                return;
            StartCoroutine(Retornar(f));
        }

        IEnumerator Retornar(FichaAtributo f)
        {
            yield return new WaitForSeconds(esperaRetorno);
            if (f == null || f.GetComponent<XRGrabInteractable>().isSelected)
                yield break;

            var t = f.transform;
            var escala = t.localScale;
            for (float k = 0f; k < 0.3f; k += Time.deltaTime)
            {
                if (f == null || f.GetComponent<XRGrabInteractable>().isSelected)
                {
                    if (f != null)
                        t.localScale = escala;
                    yield break;
                }
                t.localScale = escala * (1f - k / 0.3f);
                yield return null;
            }
            Destroy(f.gameObject);
            yield return null;
            Recalcular();
        }

        static bool EnSocket(FichaAtributo f)
        {
            var g = f.GetComponent<XRGrabInteractable>();
            return g.isSelected && g.firstInteractorSelecting is XRSocketInteractor;
        }

        void Recalcular()
        {
            var fichas = FindObjectsByType<FichaAtributo>(FindObjectsSortMode.None);
            foreach (var r in ranuras)
            {
                int vacios = sockets.Count(s => s.TipoEsperado == r.tipo && !s.hasSelection);
                // Mientras haya una ficha de este tipo fuera (en la mano o suelta), su lugar queda vacío:
                // la siguiente aparece solo cuando esa se encaja o vuelve.
                bool fuera = fichas.Any(f => f.Tipo == r.tipo && f != r.ficha && !EnSocket(f));
                bool hacenFalta = vacios > 0 && !fuera;

                if (hacenFalta && r.ficha == null)
                {
                    var nueva = Instantiate(r.plantilla, r.posicion, r.rotacion, r.padre);
                    nueva.name = r.plantilla.name;
                    nueva.SetActive(true);
                    r.ficha = nueva.GetComponent<FichaAtributo>();
                    Preparar(r.ficha);
                }
                else if (!hacenFalta && r.ficha != null)
                {
                    Destroy(r.ficha.gameObject);
                    r.ficha = null;
                }
                r.contador.text = vacios > 0 ? "×" + vacios : "";
            }
            Cambio?.Invoke();
        }
    }
}
