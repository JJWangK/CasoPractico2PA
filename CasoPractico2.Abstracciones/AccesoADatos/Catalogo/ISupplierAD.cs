using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Catalogo;

namespace CasoPractico2.Abstracciones.AccesoADatos.Catalogo
{
    public interface ISupplierAD
    {
        List<SupplierDto> Obtener();
        SupplierDto ObtenerPorId(int id);
        int Agregar(SupplierDto elDto);
        int Editar(SupplierDto elDto);
        int Eliminar(int id);
    }
}
