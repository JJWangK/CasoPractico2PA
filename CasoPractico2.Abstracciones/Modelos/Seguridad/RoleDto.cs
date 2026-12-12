using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Seguridad
{
    public class RoleDto
    {
            [Display(Name = "Código del rol")]
        public int RoleID { get; set; }

            [Display(Name = "Nombre del rol")]
            [StringLength(255)]
        public string RoleName { get; set; }
    }
}
