using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Catalogo;
using CasoPractico2.Abstracciones.Modelos.Catalogo;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Catalogo
{
    public class ProductAD : IProductAD
    {
        private readonly Contexto _elContexto;

        public ProductAD()
        {
            _elContexto = new Contexto();
        }

        public List<ProductDto> Obtener()
        {
            return (from e in _elContexto.Products
                    orderby e.ProductID
                    select new ProductDto
                    {
                        ProductID = e.ProductID,
                        ProductName = e.ProductName,
                        CategoryID = e.CategoryID,
                        SupplierID = e.SupplierID,
                        InventoryID = e.InventoryID,
                        Description = e.Description,
                        Rating = e.Rating,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy,
                        CreatedBy = e.CreatedBy
                    }).ToList();
        }

        public ProductDto ObtenerPorId(int id)
        {
            return (from e in _elContexto.Products
                    where e.ProductID == id
                    select new ProductDto
                    {
                        ProductID = e.ProductID,
                        ProductName = e.ProductName,
                        CategoryID = e.CategoryID,
                        SupplierID = e.SupplierID,
                        InventoryID = e.InventoryID,
                        Description = e.Description,
                        Rating = e.Rating,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy,
                        CreatedBy = e.CreatedBy
                    }).FirstOrDefault();
        }

        public int Agregar(ProductDto elDto)
        {
            ProductEntidad laEntidad = ConvertirAEntidad(elDto);
            _elContexto.Products.Add(laEntidad);
            return _elContexto.SaveChanges();
        }

        public int Editar(ProductDto elDto)
        {
            ProductEntidad laEntidad = _elContexto.Products.Find(elDto.ProductID);
            if (laEntidad == null)
            {
                return 0;
            }
            laEntidad.ProductName = elDto.ProductName;
            laEntidad.CategoryID = elDto.CategoryID;
            laEntidad.SupplierID = elDto.SupplierID;
            laEntidad.InventoryID = elDto.InventoryID;
            laEntidad.Description = elDto.Description;
            laEntidad.Rating = elDto.Rating;
            laEntidad.LastModified = elDto.LastModified;
            laEntidad.ModifiedBy = elDto.ModifiedBy;
            laEntidad.CreatedBy = elDto.CreatedBy;
            return _elContexto.SaveChanges();
        }

        public int Eliminar(int id)
        {
            ProductEntidad laEntidad = _elContexto.Products.Find(id);
            if (laEntidad == null)
            {
                return 0;
            }
            _elContexto.Products.Remove(laEntidad);
            return _elContexto.SaveChanges();
        }

        private ProductEntidad ConvertirAEntidad(ProductDto elDto)
        {
            return new ProductEntidad
            {
                ProductName = elDto.ProductName,
                CategoryID = elDto.CategoryID,
                SupplierID = elDto.SupplierID,
                InventoryID = elDto.InventoryID,
                Description = elDto.Description,
                Rating = elDto.Rating,
                LastModified = elDto.LastModified,
                ModifiedBy = elDto.ModifiedBy,
                CreatedBy = elDto.CreatedBy
            };
        }
    }
}
