using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Operaciones;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Operaciones
{
    public interface INotificationLN
    {
        List<NotificationDto> Obtener();
        NotificationDto ObtenerPorId(int id);
        bool Agregar(NotificationDto elDto);
        bool Editar(NotificationDto elDto);
        bool Eliminar(int id);
    }
}
