using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Seguridad
{
    public class UserActionDto
    {
            [Display(Name = "Código")]
        public decimal? Id { get; set; }

            [Display(Name = "Nombre")]
            [StringLength(50)]
        public string Name { get; set; }

            [Display(Name = "Descripción")]
            [StringLength(100)]
        public string Description { get; set; }
    }
}
