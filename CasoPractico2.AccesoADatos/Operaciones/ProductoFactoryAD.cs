using System;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Operaciones;
using CasoPractico2.Abstracciones.Modelos.Operaciones;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Operaciones
{
    public class ProductoFactoryAD : IProductoFactoryAD
    {
        private readonly Contexto _elContexto;

        public ProductoFactoryAD()
        {
            _elContexto = new Contexto();
        }

        public ResultadoProductoDto Crear(ProductoCreacionDto datos)
        {
            ResultadoProductoDto resultado;
            using (var transaccion = _elContexto.Database.BeginTransaction())
            {
                try
                {
                    CategoryEntidad categoria = ObtenerOCrearCategoria(datos);
                    SupplierEntidad proveedor = ObtenerOCrearProveedor(datos);

                    ProductEntidad producto = new ProductEntidad
                    {
                        ProductName = datos.ProductName.Trim(),
                        Description = datos.ProductDescription,
                        CategoryID = categoria.CategoryID,
                        SupplierID = proveedor.SupplierID,
                        Rating = datos.Rating,
                        LastModified = datos.FechaCreacion,
                        ModifiedBy = datos.ModifiedBy,
                        CreatedBy = datos.ModifiedBy
                    };
                    _elContexto.Products.Add(producto);
                    _elContexto.SaveChanges();

                    InventoryEntidad inventario = new InventoryEntidad
                    {
                        ProductId = producto.ProductID,
                        UnitPrice = datos.UnitPrice,
                        UnitsInStock = datos.UnitsInStock,
                        DateAdded = datos.FechaCreacion,
                        LastUpdated = datos.FechaCreacion,
                        ModifiedBy = datos.ModifiedBy
                    };
                    _elContexto.Inventory.Add(inventario);
                    _elContexto.SaveChanges();

                    producto.InventoryID = inventario.InventoryID;
                    _elContexto.SaveChanges();

                    transaccion.Commit();

                    resultado = new ResultadoProductoDto
                    {
                        ProductID = producto.ProductID,
                        InventoryID = inventario.InventoryID,
                        CategoryID = categoria.CategoryID,
                        SupplierID = proveedor.SupplierID
                    };
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
            return resultado;
        }

        private CategoryEntidad ObtenerOCrearCategoria(ProductoCreacionDto datos)
        {
            string nombre = datos.CategoryName.Trim();
            CategoryEntidad categoria = _elContexto.Categories
                .FirstOrDefault(c => c.CategoryName != null && c.CategoryName.ToLower() == nombre.ToLower());
            if (categoria != null)
            {
                return categoria;
            }
            categoria = new CategoryEntidad
            {
                CategoryName = nombre,
                Description = "Creada automáticamente por una tarea en segundo plano.",
                LastModified = datos.FechaCreacion,
                ModifiedBy = datos.ModifiedBy
            };
            _elContexto.Categories.Add(categoria);
            _elContexto.SaveChanges();
            return categoria;
        }

        private SupplierEntidad ObtenerOCrearProveedor(ProductoCreacionDto datos)
        {
            string nombre = datos.SupplierName.Trim();
            SupplierEntidad proveedor = _elContexto.Suppliers
                .FirstOrDefault(s => s.SupplierName != null && s.SupplierName.ToLower() == nombre.ToLower());
            if (proveedor != null)
            {
                return proveedor;
            }
            proveedor = new SupplierEntidad
            {
                SupplierName = nombre,
                LastModified = datos.FechaCreacion,
                ModifiedBy = datos.ModifiedBy
            };
            _elContexto.Suppliers.Add(proveedor);
            _elContexto.SaveChanges();
            return proveedor;
        }
    }
}
