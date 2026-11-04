using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>
    /// Faro que indica a dónde ir: un cristal holográfico que flota y gira sobre el objetivo,
    /// con un haz de luz vertical que se ve desde cualquier punto de la sala.
    /// </summary>
    public class GuiaEspacial : MonoBehaviour
    {
        [SerializeField] Material material;
        [SerializeField] float alturaSobreObjetivo = 1.4f;
        [SerializeField] float alturaHaz = 3f;

        Transform cristal;
        Transform haz;
        Vector3 objetivo;

        void Awake()
        {
            cristal = Crear(PrimitiveType.Sphere, "Cristal", new Vector3(0.1f, 0.17f, 0.1f));
            haz = Crear(PrimitiveType.Cylinder, "Haz", new Vector3(0.03f, alturaHaz * 0.5f, 0.03f));
            Ocultar();
        }

        Transform Crear(PrimitiveType tipo, string nombre, Vector3 escala)
        {
            var go = GameObject.CreatePrimitive(tipo);
            go.name = nombre;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            go.transform.localScale = escala;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go.transform;
        }

        public void Senalar(Vector3 posicion)
        {
            objetivo = posicion;
            gameObject.SetActive(true);
        }

        public void Ocultar() => gameObject.SetActive(false);

        void Update()
        {
            var flotar = Mathf.Sin(Time.time * 2f) * 0.06f;
            cristal.position = objetivo + Vector3.up * (alturaSobreObjetivo + flotar);
            cristal.rotation = Quaternion.Euler(0f, Time.time * 60f, 0f);
            haz.position = objetivo + Vector3.up * (alturaSobreObjetivo + 0.25f + alturaHaz * 0.5f);
        }
    }
}
