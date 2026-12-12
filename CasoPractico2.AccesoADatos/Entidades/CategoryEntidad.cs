using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico2.AccesoADatos.Entidades
{
    [Table("Categories")]
    public class CategoryEntidad
    {
        [Column("CategoryID")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryID { get; set; }

        [Column("CategoryName")]
        public string CategoryName { get; set; }

        [Column("Description")]
        public string Description { get; set; }

        [Column("LastModified")]
        public DateTime? LastModified { get; set; }

        [Column("ModifiedBy")]
        public string ModifiedBy { get; set; }
    }
}