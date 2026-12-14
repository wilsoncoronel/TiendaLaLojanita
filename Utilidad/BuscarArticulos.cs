using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TiendaLaLojanita.Utilidad
{
    public static class BuscarArticulos
    {
        public static List<T> PorNombre<T>(
            IEnumerable<T> articulos,
            string consulta,
            Func<T, string?> obtenerNombre)
        {
            ArgumentNullException.ThrowIfNull(articulos);
            ArgumentNullException.ThrowIfNull(consulta);
            ArgumentNullException.ThrowIfNull(obtenerNombre);

            return PorCampos(articulos, consulta, articulo => new[] { obtenerNombre(articulo) });
        }

        public static List<T> PorCampos<T>(
            IEnumerable<T> articulos,
            string consulta,
            Func<T, IEnumerable<string?>> obtenerCampos)
        {
            ArgumentNullException.ThrowIfNull(articulos);
            ArgumentNullException.ThrowIfNull(consulta);
            ArgumentNullException.ThrowIfNull(obtenerCampos);

            string texto = consulta.Trim();
            if (texto.Length == 0)
            {
                return new List<T>();
            }

            CompareInfo comparador = CultureInfo.InvariantCulture.CompareInfo;
            return articulos.Where(articulo =>
            {
                return obtenerCampos(articulo).Any(campo =>
                    !string.IsNullOrWhiteSpace(campo) &&
                    comparador.IndexOf(campo, texto, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0);
            }).ToList();
        }
    }
}
