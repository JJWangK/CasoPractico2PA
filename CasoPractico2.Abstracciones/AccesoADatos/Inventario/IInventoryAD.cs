using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Inventario;

namespace CasoPractico2.Abstracciones.AccesoADatos.Inventario
{
    public interface IInventoryAD
    {
        List<InventoryDto> Obtener();
        InventoryDto ObtenerPorId(int id);
        int Agregar(InventoryDto elDto);
        int Editar(InventoryDto elDto);
        int Eliminar(int id);
    }
}
