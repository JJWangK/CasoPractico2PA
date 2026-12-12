using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico2.AccesoADatos.Entidades
{
    [Table("UserRoles")]
    public class UserRoleEntidad
    {
        [Column("Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal? Id { get; set; }

        [Column("RoldID")]
        public decimal? RoldID { get; set; }

        [Column("UserID")]
        public decimal? UserID { get; set; }
    }
}