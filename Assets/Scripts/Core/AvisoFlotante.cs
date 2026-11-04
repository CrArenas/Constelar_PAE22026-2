using System.Collections;
using TMPro;
using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>Texto breve que flota en el mundo mirando al jugador y se desvanece.</summary>
    public class AvisoFlotante : MonoBehaviour
    {
        TextMeshPro texto;
        Transform cabeza;

        public static void Mostrar(string mensaje, Vector3 posicion, Color color, float duracion = 5f)
        {
            var go = new GameObject("Aviso");
            go.transform.position = posicion;
            var aviso = go.AddComponent<AvisoFlotante>();
            aviso.texto = go.AddComponent<TextMeshPro>();
            aviso.texto.text = mensaje;
            aviso.texto.fontSize = 1.4f;
            aviso.texto.color = color;
            aviso.texto.alignment = TextAlignmentOptions.Center;
            aviso.texto.textWrappingMode = TextWrappingModes.Normal;
            aviso.texto.rectTransform.sizeDelta = new Vector2(1.8f, 0.6f);
            aviso.texto.outlineWidth = 0.25f;
            aviso.texto.outlineColor = new Color32(11, 20, 48, 255);
            aviso.StartCoroutine(aviso.Vivir(duracion));
        }

        void Start()
        {
            if (Camera.main != null)
                cabeza = Camera.main.transform;
        }

        void LateUpdate()
        {
            if (cabeza != null)
                transform.rotation = Quaternion.LookRotation(transform.position - cabeza.position, Vector3.up);
        }

        IEnumerator Vivir(float duracion)
        {
            var color = texto.color;
            yield return new WaitForSeconds(duracion - 0.5f);
            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                texto.color = new Color(color.r, color.g, color.b, 1f - t / 0.5f);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
