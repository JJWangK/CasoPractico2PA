using System;
using CasoPractico2.Abstracciones.AccesoADatos.Operaciones;
using CasoPractico2.Abstracciones.LogicaDeNegocio.General.Fechas;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Operaciones;
using CasoPractico2.Abstracciones.Modelos.Operaciones;
using CasoPractico2.AccesoADatos.Operaciones;
using CasoPractico2.LogicaDeNegocio.General.Fechas;

namespace CasoPractico2.LogicaDeNegocio.Operaciones
{
    public class ProductoFactoryLN : IProductoFactoryLN
    {
        private readonly IProductoFactoryAD _productoFactoryAD;
        private readonly IFechasLN _fechasLN;

        public ProductoFactoryLN()
        {
            _productoFactoryAD = new ProductoFactoryAD();
            _fechasLN = new FechasLN();
        }

        public ResultadoProductoDto Crear(TaskDto tarea)
        {
            if (tarea == null)
            {
                throw new ArgumentNullException("tarea");
            }
            ValidarTexto(tarea.ProductName, 80, "nombre del producto");
            ValidarTexto(tarea.CategoryName, 80, "categoría del producto");
            ValidarTexto(tarea.SupplierName, 80, "proveedor del producto");
            if (tarea.ProductDescription != null && tarea.ProductDescription.Length > 200)
            {
                throw new InvalidOperationException("La descripción del producto no puede superar los 200 caracteres.");
            }
            if (!tarea.UnitPrice.HasValue || tarea.UnitPrice.Value < 0 || tarea.UnitPrice.Value > 99999999.99m)
            {
                throw new InvalidOperationException("El precio unitario debe estar entre 0 y 99999999.99.");
            }
            if (!tarea.UnitsInStock.HasValue || tarea.UnitsInStock.Value < 0)
            {
                throw new InvalidOperationException("Las unidades en existencia deben ser un número entero mayor o igual a 0.");
            }
            if (tarea.Rating.HasValue && (tarea.Rating.Value < 0 || tarea.Rating.Value > 9.99m))
            {
                throw new InvalidOperationException("La calificación debe estar entre 0 y 9.99.");
            }

            ProductoCreacionDto datos = new ProductoCreacionDto
            {
                ProductName = tarea.ProductName,
                ProductDescription = tarea.ProductDescription,
                CategoryName = tarea.CategoryName,
                SupplierName = tarea.SupplierName,
                UnitPrice = tarea.UnitPrice,
                UnitsInStock = tarea.UnitsInStock,
                Rating = tarea.Rating,
                ModifiedBy = tarea.ModifiedBy,
                FechaCreacion = _fechasLN.ObtenerFechaActual()
            };
            return _productoFactoryAD.Crear(datos);
        }

        private static void ValidarTexto(string valor, int longitud, string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new InvalidOperationException("La tarea no tiene el " + campo + ".");
            }
            if (valor.Trim().Length > longitud)
            {
                throw new InvalidOperationException("El " + campo + " no puede superar los " + longitud + " caracteres.");
            }
        }
    }
}
