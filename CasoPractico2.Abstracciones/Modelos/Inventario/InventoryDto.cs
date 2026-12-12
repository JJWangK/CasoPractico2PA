using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Inventario
{
    public class InventoryDto
    {
            [Display(Name = "Código de inventario")]
        public int InventoryID { get; set; }

            [Display(Name = "Producto")]
        public int? ProductId { get; set; }

            [Display(Name = "Precio unitario")]
        public decimal? UnitPrice { get; set; }

            [Display(Name = "Unidades en existencia")]
        public int? UnitsInStock { get; set; }

            [Display(Name = "Fecha de agregado")]
        public DateTime? DateAdded { get; set; }

            [Display(Name = "Última actualización")]
        public DateTime? LastUpdated { get; set; }

            [Display(Name = "Modificado por")]
            [StringLength(255)]
        public string ModifiedBy { get; set; }
    }
}
