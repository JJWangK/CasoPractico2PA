using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Catalogo;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Catalogo
{
    public interface ICategoryLN
    {
        List<CategoryDto> Obtener();
        CategoryDto ObtenerPorId(int id);
        bool Agregar(CategoryDto elDto);
        bool Editar(CategoryDto elDto);
        bool Eliminar(int id);
    }
}
