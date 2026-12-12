using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Catalogo;

namespace CasoPractico2.Abstracciones.AccesoADatos.Catalogo
{
    public interface IProductAD
    {
        List<ProductDto> Obtener();
        ProductDto ObtenerPorId(int id);
        int Agregar(ProductDto elDto);
        int Editar(ProductDto elDto);
        int Eliminar(int id);
    }
}
