using System.Collections;
using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>
    /// Parpadeo de pantalla para VR: un quad pegado a la cámara que se funde a un color.
    /// Se usa al cruzar portales; fundir en vez de cortar evita el mareo.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class ScreenFader : MonoBehaviour
    {
        [SerializeField] Shader fadeShader;
        [SerializeField] Color color = Color.black;
        [Tooltip("La escena arranca en negro y se abre (para llegar desde un portal).")]
        [SerializeField] bool fadeInOnStart = true;
        [SerializeField] float fadeInDuration = 0.4f;
        [Tooltip("Se reproduce al fundir a negro (parpadeo o portal).")]
        [SerializeField] AudioClip sonidoFundido;

        static readonly int ColorId = Shader.PropertyToID("_Color");

        Material material;
        MeshRenderer quad;
        Coroutine current;
        float alpha;

        void Awake()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "Fade Quad";
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            var cam = GetComponent<Camera>();
            go.transform.localPosition = new Vector3(0f, 0f, Mathf.Max(cam.nearClipPlane * 2f, 0.05f));
            go.transform.localScale = Vector3.one * 2f;

            material = new Material(fadeShader);
            quad = go.GetComponent<MeshRenderer>();
            quad.sharedMaterial = material;
            quad.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            quad.receiveShadows = false;

            SetAlpha(fadeInOnStart ? 1f : 0f);
        }

        void Start()
        {
            if (fadeInOnStart)
                StartFade(0f, fadeInDuration);
        }

        void OnDestroy()
        {
            if (material != null)
                Destroy(material);
        }

        public IEnumerator FadeOut(float duration)
        {
            if (sonidoFundido != null)
                AudioSource.PlayClipAtPoint(sonidoFundido, transform.position, 0.7f);
            return StartFade(1f, duration);
        }

        public IEnumerator FadeIn(float duration) => StartFade(0f, duration);

        IEnumerator StartFade(float target, float duration)
        {
            if (current != null)
                StopCoroutine(current);
            current = StartCoroutine(Fade(target, duration));
            return new WaitWhile(() => current != null);
        }

        IEnumerator Fade(float target, float duration)
        {
            float start = alpha;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                SetAlpha(Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t / duration)));
                yield return null;
            }
            SetAlpha(target);
            current = null;
        }

        void SetAlpha(float value)
        {
            alpha = value;
            var c = color;
            c.a = value;
            material.SetColor(ColorId, c);
            quad.enabled = value > 0.001f;
        }
    }
}
