using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Catalogo;
using CasoPractico2.Abstracciones.Modelos.Catalogo;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Catalogo
{
    public class CategoryAD : ICategoryAD
    {
        private readonly Contexto _elContexto;

        public CategoryAD()
        {
            _elContexto = new Contexto();
        }

        public List<CategoryDto> Obtener()
        {
            return (from e in _elContexto.Categories
                    orderby e.CategoryID
                    select new CategoryDto
                    {
                        CategoryID = e.CategoryID,
                        CategoryName = e.CategoryName,
                        Description = e.Description,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy
                    }).ToList();
        }

        public CategoryDto ObtenerPorId(int id)
        {
            return (from e in _elContexto.Categories
                    where e.CategoryID == id
                    select new CategoryDto
                    {
                        CategoryID = e.CategoryID,
                        CategoryName = e.CategoryName,
                        Description = e.Description,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy
                    }).FirstOrDefault();
        }

        public int Agregar(CategoryDto elDto)
        {
            CategoryEntidad laEntidad = ConvertirAEntidad(elDto);
            _elContexto.Categories.Add(laEntidad);
            return _elContexto.SaveChanges();
        }

        public int Editar(CategoryDto elDto)
        {
            CategoryEntidad laEntidad = _elContexto.Categories.Find(elDto.CategoryID);
            if (laEntidad == null)
            {
                return 0;
            }
            laEntidad.CategoryName = elDto.CategoryName;
            laEntidad.Description = elDto.Description;
            laEntidad.LastModified = elDto.LastModified;
            laEntidad.ModifiedBy = elDto.ModifiedBy;
            return _elContexto.SaveChanges();
        }

        public int Eliminar(int id)
        {
            CategoryEntidad laEntidad = _elContexto.Categories.Find(id);
            if (laEntidad == null)
            {
                return 0;
            }
            _elContexto.Categories.Remove(laEntidad);
            return _elContexto.SaveChanges();
        }

        private CategoryEntidad ConvertirAEntidad(CategoryDto elDto)
        {
            return new CategoryEntidad
            {
                CategoryName = elDto.CategoryName,
                Description = elDto.Description,
                LastModified = elDto.LastModified,
                ModifiedBy = elDto.ModifiedBy
            };
        }
    }
}
