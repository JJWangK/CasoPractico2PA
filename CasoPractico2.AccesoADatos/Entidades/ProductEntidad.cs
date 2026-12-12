using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico2.AccesoADatos.Entidades
{
    [Table("Products")]
    public class ProductEntidad
    {
        [Column("ProductID")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductID { get; set; }

        [Column("ProductName")]
        public string ProductName { get; set; }

        [Column("CategoryID")]
        public int? CategoryID { get; set; }

        [Column("SupplierID")]
        public int? SupplierID { get; set; }

        [Column("InventoryID")]
        public int? InventoryID { get; set; }

        [Column("Description")]
        public string Description { get; set; }

        [Column("Rating")]
        public decimal? Rating { get; set; }

        [Column("LastModified")]
        public DateTime? LastModified { get; set; }

        [Column("ModifiedBy")]
        public string ModifiedBy { get; set; }

        [Column("CreatedBy")]
        public string CreatedBy { get; set; }
    }
}