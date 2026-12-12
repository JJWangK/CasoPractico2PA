using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Inventario
{
    public class ComponentDto
    {
            [Display(Name = "Código")]
        public decimal ID { get; set; }

            [Display(Name = "Nombre")]
            [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
            [StringLength(50)]
        public string name { get; set; }

            [Display(Name = "Contenido")]
            [Required(ErrorMessage = "El campo Contenido es obligatorio.")]
            [StringLength(100)]
        public string content { get; set; }
    }
}
