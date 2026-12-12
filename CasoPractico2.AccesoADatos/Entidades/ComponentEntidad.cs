using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico2.AccesoADatos.Entidades
{
    [Table("Components")]
    public class ComponentEntidad
    {
        [Column("ID")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }

        [Column("name")]
        public string name { get; set; }

        [Column("content")]
        public string content { get; set; }
    }
}