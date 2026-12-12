using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Seguridad
{
    public class UserRoleDto
    {
            [Display(Name = "Código")]
        public decimal? Id { get; set; }

            [Display(Name = "Rol")]
        public decimal? RoldID { get; set; }

            [Display(Name = "Usuario")]
        public decimal? UserID { get; set; }
    }
}
