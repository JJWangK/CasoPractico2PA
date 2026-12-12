using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Operaciones;
using CasoPractico2.Abstracciones.Modelos.Operaciones;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Operaciones
{
    public class NotificationAD : INotificationAD
    {
        private readonly Contexto _elContexto;

        public NotificationAD()
        {
            _elContexto = new Contexto();
        }

        public List<NotificationDto> Obtener()
        {
            return (from e in _elContexto.Notifications
                    orderby e.id
                    select new NotificationDto
                    {
                        id = e.id,
                        user_id = e.user_id,
                        message = e.message,
                        is_read = e.is_read,
                        created_at = e.created_at
                    }).ToList();
        }

        public NotificationDto ObtenerPorId(int id)
        {
            return (from e in _elContexto.Notifications
                    where e.id == id
                    select new NotificationDto
                    {
                        id = e.id,
                        user_id = e.user_id,
                        message = e.message,
                        is_read = e.is_read,
                        created_at = e.created_at
                    }).FirstOrDefault();
        }

        public int Agregar(NotificationDto elDto)
        {
            NotificationEntidad laEntidad = ConvertirAEntidad(elDto);
            _elContexto.Notifications.Add(laEntidad);
            return _elContexto.SaveChanges();
        }

        public int Editar(NotificationDto elDto)
        {
            NotificationEntidad laEntidad = _elContexto.Notifications.Find(elDto.id);
            if (laEntidad == null)
            {
                return 0;
            }
            laEntidad.user_id = elDto.user_id;
            laEntidad.message = elDto.message;
            laEntidad.is_read = elDto.is_read;
            if (elDto.created_at.HasValue)
            {
                laEntidad.created_at = elDto.created_at.Value;
            }
            return _elContexto.SaveChanges();
        }

        public int Eliminar(int id)
        {
            NotificationEntidad laEntidad = _elContexto.Notifications.Find(id);
            if (laEntidad == null)
            {
                return 0;
            }
            _elContexto.Notifications.Remove(laEntidad);
            return _elContexto.SaveChanges();
        }

        private NotificationEntidad ConvertirAEntidad(NotificationDto elDto)
        {
            return new NotificationEntidad
            {
                user_id = elDto.user_id,
                message = elDto.message,
                is_read = elDto.is_read,
                created_at = elDto.created_at
            };
        }
    }
}
