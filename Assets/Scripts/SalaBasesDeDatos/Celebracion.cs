using System.Collections;
using UnityEngine;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Fase 3: se abre el telón central y los reflectores barren el escenario y se quedan
    /// fijos en él con luz dorada.
    /// </summary>
    public class Celebracion : MonoBehaviour
    {
        [SerializeField] Renderer telonIzquierdo;
        [SerializeField] Renderer telonDerecho;
        [Tooltip("Qué fracción de su ancho se desliza cada telón hacia afuera.")]
        [SerializeField, Range(0f, 1f)] float apertura = 0.9f;
        [SerializeField] Transform[] reflectores;
        [SerializeField] Light[] focos;
        [SerializeField] Vector3 centroEscenario = new Vector3(0f, 1.2f, -1.5f);
        [SerializeField] Color colorFinal = new Color(1f, 0.82f, 0.45f);
        [SerializeField] float duracion = 3f;
        [SerializeField] AudioClip sonido;

        static float Ancho(Renderer r, Vector3 direccion)
        {
            var s = r.bounds.size;
            return Mathf.Abs(s.x * direccion.x) + Mathf.Abs(s.y * direccion.y) + Mathf.Abs(s.z * direccion.z);
        }

        public IEnumerator Iniciar()
        {
            if (sonido != null)
                AudioSource.PlayClipAtPoint(sonido, centroEscenario);

            var izq = telonIzquierdo.transform;
            var der = telonDerecho.transform;
            var haciaIzq = Vector3.ProjectOnPlane(telonIzquierdo.bounds.center - telonDerecho.bounds.center, Vector3.up).normalized;
            var izq0 = izq.position;
            var der0 = der.position;
            var izq1 = izq0 + haciaIzq * Ancho(telonIzquierdo, haciaIzq) * apertura;
            var der1 = der0 - haciaIzq * Ancho(telonDerecho, haciaIzq) * apertura;

            var rotRef = new Quaternion[reflectores.Length];
            for (int i = 0; i < reflectores.Length; i++)
                rotRef[i] = reflectores[i].rotation;
            var rotFoco = new Quaternion[focos.Length];
            var intensidad = new float[focos.Length];
            var color = new Color[focos.Length];
            for (int i = 0; i < focos.Length; i++)
            {
                rotFoco[i] = focos[i].transform.rotation;
                intensidad[i] = focos[i].intensity;
                color[i] = focos[i].color;
            }

            for (float t = 0f; t < duracion; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / duracion);
                izq.position = Vector3.Lerp(izq0, izq1, k);
                der.position = Vector3.Lerp(der0, der1, k);

                // Barrido: los reflectores oscilan y se asientan apuntando al escenario.
                float barrido = Mathf.Sin(k * Mathf.PI * 2f) * 25f * (1f - k);
                for (int i = 0; i < reflectores.Length; i++)
                    reflectores[i].rotation = Quaternion.AngleAxis(barrido * (i % 2 == 0 ? 1f : -1f), Vector3.up) * rotRef[i];
                for (int i = 0; i < focos.Length; i++)
                {
                    var foco = focos[i].transform;
                    var alEscenario = Quaternion.LookRotation(centroEscenario - foco.position);
                    foco.rotation = Quaternion.AngleAxis(barrido * (i % 2 == 0 ? 1f : -1f), Vector3.up) * Quaternion.Slerp(rotFoco[i], alEscenario, k);
                    focos[i].intensity = Mathf.Lerp(intensidad[i], intensidad[i] * 2f, k);
                    focos[i].color = Color.Lerp(color[i], colorFinal, k);
                }
                yield return null;
            }
        }
    }
}
