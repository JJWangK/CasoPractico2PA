using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico2.AccesoADatos.Entidades
{
    [Table("Suppliers")]
    public class SupplierEntidad
    {
        [Column("SupplierID")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupplierID { get; set; }

        [Column("SupplierName")]
        public string SupplierName { get; set; }

        [Column("ContactName")]
        public string ContactName { get; set; }

        [Column("ContactTitle")]
        public string ContactTitle { get; set; }

        [Column("Phone")]
        public string Phone { get; set; }

        [Column("Address")]
        public string Address { get; set; }

        [Column("City")]
        public string City { get; set; }

        [Column("Country")]
        public string Country { get; set; }

        [Column("LastModified")]
        public DateTime? LastModified { get; set; }

        [Column("ModifiedBy")]
        public string ModifiedBy { get; set; }
    }
}