using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace TeatroCelestial
{
    /// <summary>
    /// Portal a otra escena. Dentro se ve una imagen de la sala de destino; al acercarse, la imagen se aclara,
    /// las partículas se avivan y crece un zumbido. Cuando la cabeza del jugador entra en la zona, los controles
    /// vibran, suena el paso y la pantalla funde a negro antes de cargar el destino.
    /// Se sigue la cámara (no física) porque el XR Origin se mueve sin Rigidbody.
    /// </summary>
    public class PortalTeleport : MonoBehaviour
    {
        [SerializeField] string escenaDestino;
        [SerializeField] Collider zona;
        [SerializeField] float fadeOutDuration = 0.3f;

        [Header("Inmersión")]
        [Tooltip("Superficie del portal (un Quad): en ella se pinta la vista previa.")]
        [SerializeField] Renderer superficie;
        [Tooltip("Imagen de la sala de destino que se ve dentro del portal.")]
        [SerializeField] Texture vistaPrevia;
        [Tooltip("Desde esta distancia (m) el portal empieza a reaccionar al jugador.")]
        [SerializeField] float distanciaEfecto = 6f;
        [SerializeField] AudioClip zumbido;
        [SerializeField, Range(0f, 1f)] float volumenZumbido = 0.5f;
        [SerializeField] AudioClip sonidoCruce;

        Transform head;
        bool activado;
        Material material;
        Color colorBase;
        ParticleSystem[] particulas;
        float[] tasaBase;
        AudioSource fuenteZumbido;

        void Start()
        {
            if (Camera.main != null)
                head = Camera.main.transform;

            if (superficie != null)
            {
                material = superficie.material;
                colorBase = material.color;
                if (vistaPrevia != null)
                {
                    material.mainTexture = vistaPrevia;
                    // El Quad se ve de frente desde su -Z; si el jugador llega por el otro lado, se espeja la imagen.
                    if (head != null && Vector3.Dot(superficie.transform.forward, head.position - superficie.transform.position) > 0f)
                    {
                        material.mainTextureScale = new Vector2(-1f, 1f);
                        material.mainTextureOffset = new Vector2(1f, 0f);
                    }
                }
            }

            particulas = GetComponentsInChildren<ParticleSystem>();
            tasaBase = new float[particulas.Length];
            for (int i = 0; i < particulas.Length; i++)
                tasaBase[i] = particulas[i].emission.rateOverTimeMultiplier;

            if (zumbido != null)
            {
                fuenteZumbido = gameObject.AddComponent<AudioSource>();
                fuenteZumbido.clip = zumbido;
                fuenteZumbido.loop = true;
                fuenteZumbido.spatialBlend = 1f;
                fuenteZumbido.rolloffMode = AudioRolloffMode.Linear;
                fuenteZumbido.minDistance = 1f;
                fuenteZumbido.maxDistance = distanciaEfecto * 1.5f;
                fuenteZumbido.volume = 0f;
                fuenteZumbido.Play();
            }
            Reaccionar(0f);
        }

        void Update()
        {
            if (activado || head == null || zona == null)
                return;

            var p = head.position;
            var cercano = zona.ClosestPoint(p);
            if ((cercano - p).sqrMagnitude < 1e-6f)
            {
                Cruzar();
                return;
            }
            Reaccionar(1f - Mathf.Clamp01(Vector3.Distance(cercano, p) / distanciaEfecto));
        }

        /// <param name="cerca">0 lejos, 1 en el umbral.</param>
        void Reaccionar(float cerca)
        {
            float k = cerca * cerca;
            if (material != null)
            {
                // Lejos: el color del portal con la sala apenas insinuada. Cerca: la sala se ve casi nítida.
                var c = vistaPrevia != null ? Color.Lerp(colorBase, Color.white, 0.35f + 0.5f * k) : colorBase;
                c.a = Mathf.Lerp(vistaPrevia != null ? 0.55f : colorBase.a, 0.95f, k);
                material.color = c;
            }
            for (int i = 0; i < particulas.Length; i++)
            {
                var emision = particulas[i].emission;
                emision.rateOverTimeMultiplier = tasaBase[i] * Mathf.Lerp(0.6f, 2.2f, k);
                var main = particulas[i].main;
                main.simulationSpeed = Mathf.Lerp(1f, 1.8f, k);
            }
            if (fuenteZumbido != null)
            {
                fuenteZumbido.volume = volumenZumbido * Mathf.Lerp(0.15f, 1f, k);
                fuenteZumbido.pitch = Mathf.Lerp(0.9f, 1.25f, k);
            }
        }

        void Cruzar()
        {
            activado = true;
            foreach (var mano in FindObjectsByType<XRBaseInputInteractor>(FindObjectsSortMode.None))
                mano.SendHapticImpulse(0.5f, 0.4f);
            if (sonidoCruce != null)
            {
                // El sonido sigue sonando mientras carga la otra escena.
                var go = new GameObject("Sonido portal");
                DontDestroyOnLoad(go);
                var fuente = go.AddComponent<AudioSource>();
                fuente.PlayOneShot(sonidoCruce);
                Destroy(go, sonidoCruce.length + 0.1f);
            }
            if (fuenteZumbido != null)
                fuenteZumbido.Stop();
            StartCoroutine(CambioEscena.Ir(escenaDestino, fadeOutDuration));
        }

        void OnDestroy()
        {
            if (material != null)
                Destroy(material);
        }
    }
}
