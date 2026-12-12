using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Catalogo;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Catalogo
{
    public interface ISupplierLN
    {
        List<SupplierDto> Obtener();
        SupplierDto ObtenerPorId(int id);
        bool Agregar(SupplierDto elDto);
        bool Editar(SupplierDto elDto);
        bool Eliminar(int id);
    }
}
