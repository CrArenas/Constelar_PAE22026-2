using System.Collections;
using UnityEngine;

namespace TeatroCelestial
{
    public static class Animaciones
    {
        /// <summary>Hace crecer un objeto desde escala cero hasta su escala actual.</summary>
        public static IEnumerator Aparecer(Transform t, float duracion = 0.6f)
        {
            var escala = t.localScale;
            for (float k = 0f; k < duracion; k += Time.deltaTime)
            {
                t.localScale = escala * Mathf.SmoothStep(0f, 1f, k / duracion);
                yield return null;
            }
            t.localScale = escala;
        }
    }
}
