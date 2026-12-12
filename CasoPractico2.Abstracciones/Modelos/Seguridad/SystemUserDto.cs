using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Seguridad
{
    public class SystemUserDto
    {
        public string Id { get; set; }
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; }
        [Display(Name = "Usuario")]
        public string UserName { get; set; }
        [Display(Name = "Roles")]
        public string Roles { get; set; }
    }
}
