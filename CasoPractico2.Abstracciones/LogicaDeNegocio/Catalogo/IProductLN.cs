using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Catalogo;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Catalogo
{
    public interface IProductLN
    {
        List<ProductDto> Obtener();
        ProductDto ObtenerPorId(int id);
        bool Agregar(ProductDto elDto);
        bool Editar(ProductDto elDto);
        bool Eliminar(int id);
    }
}
