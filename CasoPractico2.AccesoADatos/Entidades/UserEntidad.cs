using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico2.AccesoADatos.Entidades
{
    [Table("Users")]
    public class UserEntidad
    {
        [Column("UserID")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserID { get; set; }

        [Column("Username")]
        public string Username { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [Column("PasswordHash")]
        public string PasswordHash { get; set; }

        [Column("RoleID")]
        public int? RoleID { get; set; }

        [Column("IsActive")]
        public bool? IsActive { get; set; }

        [Column("CreatedAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("LastModified")]
        public DateTime? LastModified { get; set; }

        [Column("ModifiedBy")]
        public string ModifiedBy { get; set; }

        [Column("LastModifiedBy")]
        public string LastModifiedBy { get; set; }
    }
}