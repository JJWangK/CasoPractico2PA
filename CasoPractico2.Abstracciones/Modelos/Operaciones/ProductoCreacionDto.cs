using System;

namespace CasoPractico2.Abstracciones.Modelos.Operaciones
{
    public class ProductoCreacionDto
    {
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string CategoryName { get; set; }
        public string SupplierName { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? UnitsInStock { get; set; }
        public decimal? Rating { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
