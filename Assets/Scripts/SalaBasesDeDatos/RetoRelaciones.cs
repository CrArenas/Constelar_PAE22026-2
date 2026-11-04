using System;
using System.Linq;
using UnityEngine;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Reglas de la Fase 2: qué llaves foráneas son correctas, qué pasa al acertar (puente cian y línea en la
    /// constelación) y al fallar (puente roto y explicación). La relación N:M LIBRO↔AUTOR se rechaza siempre:
    /// hay que pasar por LIBRO_AUTOR.
    /// </summary>
    public class RetoRelaciones : MonoBehaviour
    {
        [Serializable]
        public class Relacion
        {
            [Tooltip("Tabla que guarda la llave foránea (lado «muchos»).")]
            public TablaReto conFK;
            [Tooltip("Tabla cuya llave primaria es referenciada (lado «uno»).")]
            public TablaReto conPK;
            public GameObject lineaConstelacion;
            [NonSerialized] public bool hecha;
        }

        [SerializeField] Relacion[] relaciones;
        [Header("Relación N:M que no se puede conectar directo")]
        [SerializeField] TablaReto libro;
        [SerializeField] TablaReto autor;
        [Header("Aspecto")]
        [SerializeField] Material materialValido;
        [SerializeField] Material materialInvalido;
        [SerializeField] Color colorAviso = new Color(1f, 0.72f, 0.66f);
        [SerializeField] AudioClip sonidoAcierto;
        [SerializeField] AudioClip sonidoError;

        public event Action Completado;
        public event Action Fallo;

        public bool Terminado => relaciones.All(r => r.hecha);

        void Awake()
        {
            foreach (var r in relaciones)
                if (r.lineaConstelacion != null)
                    r.lineaConstelacion.SetActive(false);
        }

        public void Intentar(ClavijaFK clavija, ConectorPK conector)
        {
            var origen = clavija.TablaOrigen;
            var destino = conector.Tabla;
            var desde = clavija.PuntoAncla;
            var hasta = conector.attachTransform != null ? conector.attachTransform.position : conector.transform.position;
            Destroy(clavija.gameObject);

            var relacion = relaciones.FirstOrDefault(r => r.conFK == origen && r.conPK == destino);
            string error = relacion == null ? Explicar(origen, destino)
                : relacion.hecha ? "Esa relación ya está construida."
                : null;

            if (error != null)
            {
                PuenteLuz.CrearRoto(desde, hasta, materialInvalido, transform);
                AvisoFlotante.Mostrar(error, PuenteLuz.PuntoArco(desde, hasta, 0.5f) + Vector3.up * 0.5f, colorAviso);
                clavija.Vibrar();
                Reproducir(sonidoError, hasta);
                Fallo?.Invoke();
                return;
            }

            relacion.hecha = true;
            PuenteLuz.CrearValido(desde, hasta, materialValido, transform);
            if (relacion.lineaConstelacion != null)
            {
                relacion.lineaConstelacion.SetActive(true);
                StartCoroutine(Animaciones.Aparecer(relacion.lineaConstelacion.transform));
            }
            Reproducir(sonidoAcierto, hasta);

            if (Terminado)
                Completado?.Invoke();
        }

        string Explicar(TablaReto origen, TablaReto destino)
        {
            if ((origen == libro && destino == autor) || (origen == autor && destino == libro))
                return "Un libro tiene varios autores y un autor escribe varios libros (N:M).\nNo se conectan directo: pasa por la tabla intermedia LIBRO_AUTOR.";

            if (relaciones.Any(r => r.conFK == destino && r.conPK == origen))
                return $"Al revés: la llave foránea va en el lado «muchos».\nLleva el conector desde {destino.NombreTabla} hasta {origen.NombreTabla}.";

            return $"{origen.NombreTabla} y {destino.NombreTabla} no se relacionan directamente en este modelo.";
        }

        static void Reproducir(AudioClip clip, Vector3 donde)
        {
            if (clip != null)
                AudioSource.PlayClipAtPoint(clip, donde);
        }
    }
}
