using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico2.AccesoADatos.Entidades
{
    [Table("Tasks")]
    public class TaskEntidad
    {
        [Column("Id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        [Column("Description")]
        public string Description { get; set; }

        [Column("Status")]
        public string Status { get; set; }

        [Column("DueDate")]
        public DateTime? DueDate { get; set; }

        [Column("CreatedAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("LastModified")]
        public DateTime? LastModified { get; set; }

        [Column("ModifiedBy")]
        public string ModifiedBy { get; set; }
    }
}