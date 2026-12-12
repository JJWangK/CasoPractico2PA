using CasoPractico2.Abstracciones.LogicaDeNegocio.General.Fechas;
using System;
using System.Configuration;

namespace CasoPractico2.LogicaDeNegocio.General.Fechas
{
    public class FechasLN : IFechasLN
    {
        public DateTime ObtenerFechaActual()
        {
            string zonaHorariaConfig = ConfigurationManager.AppSettings["ZonaHoraria"];
            int zonaHoraria = !string.IsNullOrEmpty(zonaHorariaConfig) ? int.Parse(zonaHorariaConfig) : 0;
            return DateTime.UtcNow.AddHours(zonaHoraria);
        }
    }
}
