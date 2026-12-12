using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Catalogo
{
    public class SupplierDto
    {
            [Display(Name = "Código del proveedor")]
        public int SupplierID { get; set; }

            [Display(Name = "Nombre del proveedor")]
            [StringLength(255)]
        public string SupplierName { get; set; }

            [Display(Name = "Nombre de contacto")]
            [StringLength(255)]
        public string ContactName { get; set; }

            [Display(Name = "Cargo de contacto")]
            [StringLength(255)]
        public string ContactTitle { get; set; }

            [Display(Name = "Teléfono")]
            [StringLength(255)]
        public string Phone { get; set; }

            [Display(Name = "Dirección")]
            [StringLength(1000)]
        public string Address { get; set; }

            [Display(Name = "Ciudad")]
            [StringLength(255)]
        public string City { get; set; }

            [Display(Name = "País")]
            [StringLength(255)]
        public string Country { get; set; }

            [Display(Name = "Última modificación")]
        public DateTime? LastModified { get; set; }

            [Display(Name = "Modificado por")]
            [StringLength(255)]
        public string ModifiedBy { get; set; }
    }
}
