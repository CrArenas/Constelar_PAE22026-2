using TMPro;
using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>Rótulo de texto fijo en el mundo (nombre de una tabla, de una columna, etc.).</summary>
    public static class Etiqueta
    {
        static readonly Color32 ColorContorno = new Color32(11, 20, 48, 255);
        static readonly Color ColorAcento = new Color(0.31f, 0.89f, 0.96f);
        static Sprite fondo, acento;

        /// <summary>
        /// Crea un rótulo hijo de <paramref name="padre"/> en <paramref name="posicion"/> (mundo).
        /// Con <paramref name="mirarJugador"/> gira hacia la cabeza; si no, mira en <paramref name="haciaDonde"/>.
        /// El tamaño de letra se ajusta solo para caber en <paramref name="ancho"/> × <paramref name="alto"/> metros.
        /// Con <paramref name="placa"/> el texto va sobre una placa azul noche con borde dorado y franja cian,
        /// el mismo estilo de los paneles de instrucciones, ajustada al tamaño del texto.
        /// </summary>
        public static TextMeshPro Crear(string texto, Transform padre, Vector3 posicion, Color color,
            float ancho, float alto, float tamanoMaximo, bool mirarJugador = false, Vector3 haciaDonde = default, bool placa = false)
        {
            var go = new GameObject("Etiqueta");
            go.transform.SetParent(padre, true);
            go.transform.position = posicion;
            if (mirarJugador)
                go.AddComponent<MirarJugador>();
            else if (haciaDonde.sqrMagnitude > 1e-4f)
                // TextMeshPro se lee de frente cuando su eje +Z apunta en sentido contrario a quien mira.
                go.transform.rotation = Quaternion.LookRotation(-haciaDonde, Vector3.up);

            var t = go.AddComponent<TextMeshPro>();
            t.text = texto;
            t.color = color;
            t.fontStyle = FontStyles.Bold;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.enableAutoSizing = true;
            t.fontSizeMin = tamanoMaximo * 0.15f;
            t.fontSizeMax = tamanoMaximo;
            t.outlineWidth = 0.25f;
            t.outlineColor = ColorContorno;
            // Con placa, el texto se ajusta dentro de los márgenes para que la placa no pase de ancho × alto.
            float margen = placa ? alto * MargenPlaca : 0f;
            t.rectTransform.sizeDelta = new Vector2(ancho - margen * 3f, alto - margen * 2f);
            if (placa)
                CrearPlaca(t, margen);
            return t;
        }

        const float MargenPlaca = 0.15f;

        static void CrearPlaca(TextMeshPro t, float margen)
        {
            if (fondo == null)
            {
                fondo = Resources.Load<Sprite>("Placa/Fondo");
                acento = Resources.Load<Sprite>("Placa/Acento");
            }
            t.ForceMeshUpdate();
            var texto = t.textBounds;
            var tamano = new Vector2(texto.size.x + margen * 3f, texto.size.y + margen * 2f);

            // Las esquinas del sprite miden 1 unidad: la escala del objeto fija su radio en metros y
            // el tamaño «sliced» se divide por ella para que la placa mida lo que debe.
            float radio = Mathf.Min(tamano.y * 0.3f, 0.6f);
            var placa = CrearSprite("Placa", fondo, t.transform, new Vector3(texto.center.x, texto.center.y, 0.005f), radio, tamano / radio, Color.white, -2);

            var franja = new Vector2(margen * 0.35f, tamano.y - margen * 1.2f);
            // Las puntas de la franja son medio círculo: su radio es la mitad de su ancho.
            float radioFranja = franja.x * 0.5f;
            // Placa y texto son transparentes: el orden de dibujo (placa -2, franja -1, texto 0) evita que
            // la placa tape el texto según el ángulo.
            CrearSprite("Acento", acento, placa.transform, new Vector3((-tamano.x * 0.5f + margen * 0.9f) / radio, 0f, -0.002f / radio),
                radioFranja / radio, franja / radioFranja, ColorAcento, -1);
        }

        static SpriteRenderer CrearSprite(string nombre, Sprite sprite, Transform padre, Vector3 local, float escala, Vector2 tamano, Color color, int orden)
        {
            var go = new GameObject(nombre);
            go.transform.SetParent(padre, false);
            go.transform.localPosition = local;
            go.transform.localScale = Vector3.one * escala;
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.drawMode = SpriteDrawMode.Sliced;
            r.size = tamano;
            r.color = color;
            r.sortingOrder = orden;
            return r;
        }
    }
}
