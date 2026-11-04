using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TeatroCelestial
{
    /// <summary>Viaje entre escenas con fundido a negro (cómodo en VR).</summary>
    public static class CambioEscena
    {
        public static IEnumerator Ir(string escena, float fundido = 0.3f)
        {
            var cam = Camera.main;
            var fader = cam != null ? cam.GetComponent<ScreenFader>() : null;
            if (fader != null)
                yield return fader.FadeOut(fundido);
            yield return SceneManager.LoadSceneAsync(escena);
        }
    }
}
