using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Seguridad
{
    public class UserDto
    {
            [Display(Name = "Código del usuario")]
        public int UserID { get; set; }

            [Display(Name = "Nombre de usuario")]
            [StringLength(255)]
        public string Username { get; set; }

            [Display(Name = "Correo electrónico")]
            [StringLength(255)]
        public string Email { get; set; }

            [Display(Name = "Contraseña (hash)")]
            [StringLength(255)]
        public string PasswordHash { get; set; }

            [Display(Name = "Rol")]
        public int? RoleID { get; set; }

            [Display(Name = "Activo")]
        public bool? IsActive { get; set; }

            [Display(Name = "Fecha de creación")]
        public DateTime? CreatedAt { get; set; }

            [Display(Name = "Última modificación")]
        public DateTime? LastModified { get; set; }

            [Display(Name = "Modificado por")]
            [StringLength(255)]
        public string ModifiedBy { get; set; }

            [Display(Name = "Modificado por (último)")]
            [StringLength(50)]
        public string LastModifiedBy { get; set; }
    }
}
