using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Inventario;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Inventario
{
    public interface IInventoryLN
    {
        List<InventoryDto> Obtener();
        InventoryDto ObtenerPorId(int id);
        bool Agregar(InventoryDto elDto);
        bool Editar(InventoryDto elDto);
        bool Eliminar(int id);
    }
}
