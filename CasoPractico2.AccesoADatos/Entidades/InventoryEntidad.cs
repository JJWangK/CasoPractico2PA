using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico2.AccesoADatos.Entidades
{
    [Table("Inventory")]
    public class InventoryEntidad
    {
        [Column("InventoryID")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InventoryID { get; set; }

        [Column("ProductId")]
        public int? ProductId { get; set; }

        [Column("UnitPrice")]
        public decimal? UnitPrice { get; set; }

        [Column("UnitsInStock")]
        public int? UnitsInStock { get; set; }

        [Column("DateAdded")]
        public DateTime? DateAdded { get; set; }

        [Column("LastUpdated")]
        public DateTime? LastUpdated { get; set; }

        [Column("ModifiedBy")]
        public string ModifiedBy { get; set; }
    }
}