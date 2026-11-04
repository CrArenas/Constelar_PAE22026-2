using UnityEngine;

namespace TeatroCelestial
{
    /// <summary>Contenido del panel que explica una fase antes de empezarla.</summary>
    [CreateAssetMenu(menuName = "Teatro Celestial/Instrucción de fase", fileName = "Instruccion_")]
    public class FaseInstruccion : ScriptableObject
    {
        public string etiqueta = "Fase 1";
        public string titulo;
        public Sprite imagen;
        public string encabezadoQueHacer = "Qué vas a hacer";
        [TextArea(3, 8)] public string queHacer;
        public string encabezadoAnalogia = "Imagínalo así";
        [TextArea(3, 8)] public string analogia;
        public string encabezadoBasesDeDatos = "En bases de datos";
        [TextArea(3, 8)] public string enBasesDeDatos;
        public string textoBoton = "Comenzar";
    }
}
