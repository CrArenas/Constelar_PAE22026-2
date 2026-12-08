namespace TeatroCelestial.BasesDeDatos
{
    /// <summary>Tipo de una ficha de atributo y del socket que la recibe. PK es la llave dorada.</summary>
    public enum TipoDato
    {
        INT,
        VARCHAR,
        DATE,
        BOOLEAN,
        DECIMAL,
        PK
    }

    public static class TipoDatoExtensiones
    {
        /// <summary>Qué guarda el tipo y un ejemplo de la biblioteca; se muestra al agarrar la ficha.</summary>
        public static string Explicacion(this TipoDato tipo) => tipo switch
        {
            TipoDato.INT => "Número entero, sin decimales.\nEj.: id_libro = 42 en un préstamo",
            TipoDato.VARCHAR => "Texto de largo variable.\nEj.: titulo = 'Cien años de soledad'",
            TipoDato.DATE => "Una fecha: año, mes y día.\nEj.: fecha_prestamo = 2026-12-08",
            TipoDato.BOOLEAN => "Solo dos valores: verdadero o falso.\nEj.: disponible = true",
            TipoDato.DECIMAL => "Número con decimales exactos.\nEj.: precio = 45900.50",
            TipoDato.PK => "Identifica cada fila: no se repite ni queda vacío.\nEj.: id_usuario = 7, solo un usuario lo tiene",
            _ => ""
        };
    }
}
