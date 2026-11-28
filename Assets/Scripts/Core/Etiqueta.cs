using TMPro;
using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>Rótulo de texto fijo en el mundo (nombre de una tabla, de una columna, etc.).</summary>
    public static class Etiqueta
    {
        static readonly Color32 ColorContorno = new Color32(11, 20, 48, 255);

        /// <summary>
        /// Crea un rótulo hijo de <paramref name="padre"/> en <paramref name="posicion"/> (mundo).
        /// Con <paramref name="mirarJugador"/> gira hacia la cabeza; si no, mira en <paramref name="haciaDonde"/>.
        /// El tamaño de letra se ajusta solo para caber en <paramref name="ancho"/> × <paramref name="alto"/> metros.
        /// </summary>
        public static TextMeshPro Crear(string texto, Transform padre, Vector3 posicion, Color color,
            float ancho, float alto, float tamanoMaximo, bool mirarJugador = false, Vector3 haciaDonde = default)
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
            t.fontSizeMin = tamanoMaximo * 0.3f;
            t.fontSizeMax = tamanoMaximo;
            t.outlineWidth = 0.25f;
            t.outlineColor = ColorContorno;
            t.rectTransform.sizeDelta = new Vector2(ancho, alto);
            return t;
        }
    }
}
