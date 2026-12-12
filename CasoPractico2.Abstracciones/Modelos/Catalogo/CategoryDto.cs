using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Catalogo
{
    public class CategoryDto
    {
            [Display(Name = "Código")]
        public int CategoryID { get; set; }

            [Display(Name = "Nombre de la categoría")]
            [StringLength(255)]
        public string CategoryName { get; set; }

            [Display(Name = "Descripción")]
            [StringLength(1000)]
        public string Description { get; set; }

            [Display(Name = "Última modificación")]
        public DateTime? LastModified { get; set; }

            [Display(Name = "Modificado por")]
            [StringLength(255)]
        public string ModifiedBy { get; set; }
    }
}
