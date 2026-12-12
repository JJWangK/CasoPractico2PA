using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Operaciones;
using CasoPractico2.Abstracciones.Modelos.Operaciones;
using CasoPractico2.Abstracciones.AccesoADatos.Operaciones;
using CasoPractico2.AccesoADatos.Operaciones;
using CasoPractico2.Abstracciones.LogicaDeNegocio.General.Fechas;
using CasoPractico2.LogicaDeNegocio.General.Fechas;

namespace CasoPractico2.LogicaDeNegocio.Operaciones
{
    public class NotificationLN : INotificationLN
    {
        private readonly INotificationAD _notificationAD;
        private readonly IFechasLN _fechasLN;

        public NotificationLN()
        {
            _notificationAD = new NotificationAD();
            _fechasLN = new FechasLN();
        }

        public List<NotificationDto> Obtener()
        {
            try
            {
                return _notificationAD.Obtener().OrderBy(x => x.id).ToList();
            }
            catch
            {
                return new List<NotificationDto>();
            }
        }

        public NotificationDto ObtenerPorId(int id)
        {
            try
            {
                return _notificationAD.ObtenerPorId(id);
            }
            catch
            {
                return null;
            }
        }

        public bool Agregar(NotificationDto elDto)
        {
            try
            {
                elDto.created_at = _fechasLN.ObtenerFechaActual();
                elDto.is_read = false;
                return _notificationAD.Agregar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Editar(NotificationDto elDto)
        {
            try
            {
                return _notificationAD.Editar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            try
            {
                return _notificationAD.Eliminar(id) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
