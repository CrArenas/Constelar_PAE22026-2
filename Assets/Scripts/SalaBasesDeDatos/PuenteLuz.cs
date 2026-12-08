using System.Collections;
using UnityEngine;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Haces de luz entre tablas: arco cian con pata de gallo en el extremo "muchos" (relación válida)
    /// o arco rojo que se parte y cae (relación inválida).
    /// </summary>
    public static class PuenteLuz
    {
        const int Segmentos = 24;
        const float AlturaArco = 0.35f;

        public static Vector3 PuntoArco(Vector3 a, Vector3 b, float t, float altura = AlturaArco)
        {
            var p = Vector3.Lerp(a, b, t);
            p.y += altura * 4f * t * (1f - t);
            return p;
        }

        public static void DibujarArco(LineRenderer lr, Vector3 a, Vector3 b, float altura = AlturaArco, float desde = 0f, float hasta = 1f)
        {
            lr.positionCount = Segmentos + 1;
            for (int i = 0; i <= Segmentos; i++)
                lr.SetPosition(i, PuntoArco(a, b, Mathf.Lerp(desde, hasta, i / (float)Segmentos), altura));
        }

        public static LineRenderer CrearLinea(string nombre, Transform padre, Material material, float ancho)
        {
            var go = new GameObject(nombre);
            go.transform.SetParent(padre, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.sharedMaterial = material;
            lr.widthMultiplier = ancho;
            lr.numCapVertices = 4;
            lr.numCornerVertices = 2;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            return lr;
        }

        /// <summary>
        /// Puente permanente. <paramref name="muchos"/> es el extremo de la tabla con la FK.
        /// Al apuntarlo con el rayo muestra <paramref name="info"/> (qué relación es).
        /// </summary>
        public static GameObject CrearValido(Vector3 muchos, Vector3 uno, Material material, Transform padre, string info)
        {
            var raiz = new GameObject("Puente " + muchos + "→" + uno);
            raiz.transform.SetParent(padre, true);

            var haz = CrearLinea("Haz", raiz.transform, material, 0.03f);
            DibujarArco(haz, muchos, uno);

            // Pata de gallo: tres puntas que se abren hacia la tabla del lado "muchos".
            var pata = CrearLinea("PataDeGallo", raiz.transform, material, 0.02f);
            var dir = (PuntoArco(muchos, uno, 0.06f) - muchos).normalized;
            var lateral = Vector3.Cross(dir, Vector3.up);
            if (lateral.sqrMagnitude < 1e-4f)
                lateral = Vector3.right;
            lateral.Normalize();
            var baseP = muchos + dir * 0.22f;
            pata.positionCount = 5;
            pata.SetPositions(new[] { muchos + lateral * 0.1f, baseP, muchos, baseP, muchos - lateral * 0.1f });

            AgregarInfo(raiz, muchos, uno, info);
            raiz.AddComponent<Encendido>();
            return raiz;
        }

        /// <summary>Colisionadores a lo largo del arco para que el rayo pueda apuntarlo, y la placa que se ve al hacerlo.</summary>
        static void AgregarInfo(GameObject raiz, Vector3 a, Vector3 b, string info)
        {
            const int Tramos = 8;
            for (int i = 0; i < Tramos; i++)
            {
                var p0 = PuntoArco(a, b, i / (float)Tramos);
                var p1 = PuntoArco(a, b, (i + 1) / (float)Tramos);
                var tramo = new GameObject("Tramo " + i);
                tramo.transform.SetParent(raiz.transform, false);
                tramo.transform.SetPositionAndRotation((p0 + p1) * 0.5f, Quaternion.FromToRotation(Vector3.up, p1 - p0));
                var col = tramo.AddComponent<CapsuleCollider>();
                col.radius = 0.06f;
                col.height = Vector3.Distance(p0, p1) + col.radius * 2f;
            }
            raiz.AddComponent<InfoAlApuntar>().Configurar(info, PuntoArco(a, b, 0.5f) + Vector3.up * 0.3f);
        }

        public static void CrearRoto(Vector3 a, Vector3 b, Material material, Transform padre)
        {
            var raiz = new GameObject("Puente roto");
            raiz.transform.SetParent(padre, true);
            var mitadA = CrearLinea("MitadA", raiz.transform, material, 0.03f);
            var mitadB = CrearLinea("MitadB", raiz.transform, material, 0.03f);
            DibujarArco(mitadA, a, b, AlturaArco, 0f, 0.48f);
            DibujarArco(mitadB, a, b, AlturaArco, 0.52f, 1f);
            raiz.AddComponent<Caida>().Iniciar(mitadA, mitadB);
        }

        /// <summary>El puente válido aparece creciendo de grosor.</summary>
        class Encendido : MonoBehaviour
        {
            IEnumerator Start()
            {
                var lineas = GetComponentsInChildren<LineRenderer>();
                var anchos = System.Array.ConvertAll(lineas, l => l.widthMultiplier);
                for (float t = 0f; t < 0.5f; t += Time.deltaTime)
                {
                    for (int i = 0; i < lineas.Length; i++)
                        lineas[i].widthMultiplier = anchos[i] * Mathf.SmoothStep(0f, 1f, t / 0.5f);
                    yield return null;
                }
                for (int i = 0; i < lineas.Length; i++)
                    lineas[i].widthMultiplier = anchos[i];
            }
        }

        /// <summary>El puente inválido se sostiene un instante, se parte en dos y cae.</summary>
        class Caida : MonoBehaviour
        {
            LineRenderer[] mitades;

            public void Iniciar(params LineRenderer[] partes) => mitades = partes;

            IEnumerator Start()
            {
                yield return new WaitForSeconds(0.35f);
                var vel = new float[mitades.Length];
                var ancho = mitades[0].widthMultiplier;
                for (float t = 0f; t < 1.2f; t += Time.deltaTime)
                {
                    for (int m = 0; m < mitades.Length; m++)
                    {
                        vel[m] += 9.81f * Time.deltaTime * (m == 0 ? 0.8f : 1f);
                        var lr = mitades[m];
                        for (int i = 0; i < lr.positionCount; i++)
                            lr.SetPosition(i, lr.GetPosition(i) + Vector3.down * vel[m] * Time.deltaTime);
                        lr.widthMultiplier = ancho * (1f - t / 1.2f);
                    }
                    yield return null;
                }
                Destroy(gameObject);
            }
        }
    }
}
