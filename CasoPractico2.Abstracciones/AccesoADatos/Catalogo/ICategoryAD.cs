using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Catalogo;

namespace CasoPractico2.Abstracciones.AccesoADatos.Catalogo
{
    public interface ICategoryAD
    {
        List<CategoryDto> Obtener();
        CategoryDto ObtenerPorId(int id);
        int Agregar(CategoryDto elDto);
        int Editar(CategoryDto elDto);
        int Eliminar(int id);
    }
}
