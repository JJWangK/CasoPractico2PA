using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Inventario;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Inventario
{
    public interface IComponentLN
    {
        List<ComponentDto> Obtener();
        ComponentDto ObtenerPorId(decimal id);
        bool Agregar(ComponentDto elDto);
        bool Editar(ComponentDto elDto);
        bool Eliminar(decimal id);
    }
}
