using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Operaciones
{
    public class NotificationDto
    {
            [Display(Name = "Código")]
        public int id { get; set; }

            [Display(Name = "Usuario")]
        public int user_id { get; set; }

            [Display(Name = "Mensaje")]
            [Required(ErrorMessage = "El campo Mensaje es obligatorio.")]
            [StringLength(255)]
        public string message { get; set; }

            [Display(Name = "Leída")]
        public bool? is_read { get; set; }

            [Display(Name = "Fecha de creación")]
        public DateTime? created_at { get; set; }
    }
}
