using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>
    /// Contorno sutil que indica "interactúa con esto". Lo dibuja el Free Outline (Linework Lite) del
    /// renderer de URP para todo objeto en la capa de renderizado "Resaltado"; aquí solo se entra o sale de ella.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class Resaltable : MonoBehaviour
    {
        public const string CapaResaltado = "Resaltado";

        [SerializeField] bool activo;

        static uint bitResaltado;
        Renderer[] renderers;

        public bool Activo
        {
            get => activo;
            set
            {
                activo = value;
                Aplicar();
            }
        }

        void Awake()
        {
            if (bitResaltado == 0)
                bitResaltado = RenderingLayerMask.GetMask(CapaResaltado);
            renderers = GetComponents<Renderer>();
            Aplicar();
        }

        void Aplicar()
        {
            if (renderers == null)
                return;
            foreach (var r in renderers)
                r.renderingLayerMask = activo ? r.renderingLayerMask | bitResaltado : r.renderingLayerMask & ~bitResaltado;
        }
    }
}
