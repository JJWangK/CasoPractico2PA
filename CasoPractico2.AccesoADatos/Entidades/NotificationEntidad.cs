using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico2.AccesoADatos.Entidades
{
    [Table("Notifications")]
    public class NotificationEntidad
    {
        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        [Column("user_id")]
        public int user_id { get; set; }

        [Column("message")]
        public string message { get; set; }

        [Column("is_read")]
        public bool? is_read { get; set; }

        [Column("created_at")]
        public DateTime? created_at { get; set; }
    }
}