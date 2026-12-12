using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Operaciones;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Operaciones
{
    public interface ITaskLN
    {
        List<TaskDto> Obtener();
        TaskDto ObtenerPorId(int id);
        TaskDto TomarSiguienteTarea();
        bool Agregar(TaskDto elDto);
        bool Editar(TaskDto elDto);
        bool Completar(TaskDto tarea, int productId, int inventoryId);
        bool MarcarError(TaskDto tarea, string error);
        bool Eliminar(int id);
    }
}
