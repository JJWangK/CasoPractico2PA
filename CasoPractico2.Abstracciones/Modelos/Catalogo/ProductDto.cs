using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Catalogo
{
    public class ProductDto
    {
            [Display(Name = "Código del producto")]
        public int ProductID { get; set; }

            [Display(Name = "Nombre del producto")]
            [StringLength(255)]
        public string ProductName { get; set; }

            [Display(Name = "Categoría")]
        public int? CategoryID { get; set; }

            [Display(Name = "Proveedor")]
        public int? SupplierID { get; set; }

            [Display(Name = "Inventario")]
        public int? InventoryID { get; set; }

            [Display(Name = "Descripción")]
            [StringLength(1000)]
        public string Description { get; set; }

            [Display(Name = "Calificación")]
        public decimal? Rating { get; set; }

            [Display(Name = "Última modificación")]
        public DateTime? LastModified { get; set; }

            [Display(Name = "Modificado por")]
            [StringLength(255)]
        public string ModifiedBy { get; set; }

            [Display(Name = "Creado por")]
            [StringLength(100)]
        public string CreatedBy { get; set; }
    }
}
