using System.Collections;
using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>
    /// Música de fondo continua: la primera instancia sobrevive a los cambios de escena, así la pista no se
    /// corta ni reinicia al cruzar portales. Las copias en otras escenas se descartan.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class MusicaAmbiente : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] float volumen = 0.25f;
        [SerializeField] float fundidoEntrada = 2f;

        static MusicaAmbiente actual;

        void Awake()
        {
            if (actual != null)
            {
                Destroy(gameObject);
                return;
            }
            actual = this;
            DontDestroyOnLoad(gameObject);

            var fuente = GetComponent<AudioSource>();
            fuente.loop = true;
            fuente.spatialBlend = 0f;
            fuente.volume = 0f;
            fuente.Play();
            StartCoroutine(Subir(fuente));
        }

        IEnumerator Subir(AudioSource fuente)
        {
            for (float t = 0f; t < fundidoEntrada; t += Time.unscaledDeltaTime)
            {
                fuente.volume = Mathf.Lerp(0f, volumen, t / fundidoEntrada);
                yield return null;
            }
            fuente.volume = volumen;
        }

        void OnDestroy()
        {
            if (actual == this)
                actual = null;
        }
    }
}
