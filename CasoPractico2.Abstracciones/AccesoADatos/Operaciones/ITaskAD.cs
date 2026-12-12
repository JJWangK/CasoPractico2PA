using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Operaciones;

namespace CasoPractico2.Abstracciones.AccesoADatos.Operaciones
{
    public interface ITaskAD
    {
        List<TaskDto> Obtener();
        TaskDto ObtenerPorId(int id);
        TaskDto TomarSiguienteTarea(DateTime fechaActual);
        int Agregar(TaskDto elDto);
        int Editar(TaskDto elDto);
        int Eliminar(int id);
    }
}
