using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Catalogo;
using CasoPractico2.Abstracciones.Modelos.Catalogo;
using CasoPractico2.Abstracciones.AccesoADatos.Catalogo;
using CasoPractico2.AccesoADatos.Catalogo;
using CasoPractico2.Abstracciones.LogicaDeNegocio.General.Fechas;
using CasoPractico2.LogicaDeNegocio.General.Fechas;

namespace CasoPractico2.LogicaDeNegocio.Catalogo
{
    public class CategoryLN : ICategoryLN
    {
        private readonly ICategoryAD _categoryAD;
        private readonly IFechasLN _fechasLN;

        public CategoryLN()
        {
            _categoryAD = new CategoryAD();
            _fechasLN = new FechasLN();
        }

        public List<CategoryDto> Obtener()
        {
            try
            {
                return _categoryAD.Obtener().OrderBy(x => x.CategoryName).ToList();
            }
            catch
            {
                return new List<CategoryDto>();
            }
        }

        public CategoryDto ObtenerPorId(int id)
        {
            try
            {
                return _categoryAD.ObtenerPorId(id);
            }
            catch
            {
                return null;
            }
        }

        public bool Agregar(CategoryDto elDto)
        {
            try
            {
                elDto.LastModified = _fechasLN.ObtenerFechaActual();
                return _categoryAD.Agregar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Editar(CategoryDto elDto)
        {
            try
            {
                elDto.LastModified = _fechasLN.ObtenerFechaActual();
                return _categoryAD.Editar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            try
            {
                return _categoryAD.Eliminar(id) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
