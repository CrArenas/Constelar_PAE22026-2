using System;
using System.Linq;
using UnityEngine;

namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>
    /// Reglas de la Fase 2: qué llaves foráneas son correctas, qué pasa al acertar (puente cian y línea en la
    /// constelación) y al fallar (puente roto y el tipo de error, para que la sala muestre la corrección).
    /// La relación N:M LIBRO↔AUTOR se rechaza siempre: hay que pasar por LIBRO_AUTOR.
    /// </summary>
    public class RetoRelaciones : MonoBehaviour
    {
        public enum Error
        {
            /// <summary>Conectó directo las dos tablas de una relación N:M.</summary>
            MuchosAMuchos,
            /// <summary>La relación existe, pero la llave foránea salió del lado «uno».</summary>
            AlReves,
            /// <summary>Las dos tablas no se relacionan en este modelo.</summary>
            SinRelacion
        }

        [Serializable]
        public class Relacion
        {
            [Tooltip("Tabla que guarda la llave foránea (lado «muchos»).")]
            public TablaReto conFK;
            [Tooltip("Tabla cuya llave primaria es referenciada (lado «uno»).")]
            public TablaReto conPK;
            public GameObject lineaConstelacion;
            [Tooltip("Línea extra en la placa que sale al apuntar el puente (p. ej. que es la mitad de una N:M).")]
            public string nota;
            [NonSerialized] public bool hecha;
        }

        [SerializeField] Relacion[] relaciones;
        [Header("Relación N:M que no se puede conectar directo")]
        [SerializeField] TablaReto libro;
        [SerializeField] TablaReto autor;
        [Header("Aspecto")]
        [SerializeField] Material materialValido;
        [SerializeField] Material materialInvalido;
        [SerializeField] AudioClip sonidoAcierto;
        [SerializeField] AudioClip sonidoError;

        public event Action Completado;
        /// <summary>Conexión equivocada: tipo de error, tabla de donde salió el conector y tabla donde se soltó.</summary>
        public event Action<Error, TablaReto, TablaReto> Fallo;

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
            if (relacion != null && relacion.hecha)
            {
                // Ya estaba construida: no es un error de modelado, el conector solo desaparece.
                clavija.Vibrar();
                Reproducir(sonidoError, hasta);
                return;
            }

            if (relacion == null)
            {
                PuenteLuz.CrearRoto(desde, hasta, materialInvalido, transform);
                clavija.Vibrar();
                Reproducir(sonidoError, hasta);
                Fallo?.Invoke(Clasificar(origen, destino), origen, destino);
                return;
            }

            relacion.hecha = true;
            PuenteLuz.CrearValido(desde, hasta, materialValido, transform, Describir(relacion));
            if (relacion.lineaConstelacion != null)
            {
                relacion.lineaConstelacion.SetActive(true);
                StartCoroutine(Animaciones.Aparecer(relacion.lineaConstelacion.transform));
            }
            Reproducir(sonidoAcierto, hasta);

            if (Terminado)
                Completado?.Invoke();
        }

        /// <summary>Texto de la placa del puente: tipo de relación, cardinalidad y qué significa.</summary>
        static string Describir(Relacion r)
        {
            string uno = r.conPK.NombreTabla, muchos = r.conFK.NombreTabla;
            var texto = $"RELACIÓN 1:N\n<size=55%><color=#E8F4FF>{uno} (1) ── (N) {muchos}\n" +
                        $"Cada fila de {muchos} apunta a una sola de {uno};\nuna fila de {uno} puede tener muchas en {muchos}.";
            if (!string.IsNullOrWhiteSpace(r.nota))
                texto += "\n<color=#4FE3F5>" + r.nota + "</color>";
            return texto + "</color></size>";
        }

        Error Clasificar(TablaReto origen, TablaReto destino)
        {
            if ((origen == libro && destino == autor) || (origen == autor && destino == libro))
                return Error.MuchosAMuchos;
            if (relaciones.Any(r => r.conFK == destino && r.conPK == origen))
                return Error.AlReves;
            return Error.SinRelacion;
        }

        static void Reproducir(AudioClip clip, Vector3 donde)
        {
            if (clip != null)
                AudioSource.PlayClipAtPoint(clip, donde);
        }
    }
}
