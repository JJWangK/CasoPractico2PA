using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Operaciones;

namespace CasoPractico2.Abstracciones.AccesoADatos.Operaciones
{
    public interface INotificationAD
    {
        List<NotificationDto> Obtener();
        NotificationDto ObtenerPorId(int id);
        int Agregar(NotificationDto elDto);
        int Editar(NotificationDto elDto);
        int Eliminar(int id);
    }
}
