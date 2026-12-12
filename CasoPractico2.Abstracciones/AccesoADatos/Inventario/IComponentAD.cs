using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Inventario;

namespace CasoPractico2.Abstracciones.AccesoADatos.Inventario
{
    public interface IComponentAD
    {
        List<ComponentDto> Obtener();
        ComponentDto ObtenerPorId(decimal id);
        int Agregar(ComponentDto elDto);
        int Editar(ComponentDto elDto);
        int Eliminar(decimal id);
    }
}
