using System;
using System.ComponentModel.DataAnnotations;

namespace CasoPractico2.Abstracciones.Modelos.Operaciones
{
    public class TaskDto
    {
        [Display(Name = "Código de la tarea")]
        public int Id { get; set; }

        [Display(Name = "Nombre de la tarea")]
        [StringLength(255)]
        public string Name { get; set; }

        [Display(Name = "Datos del producto")]
        [StringLength(1000)]
        public string Description { get; set; }

        [Display(Name = "Estado")]
        [StringLength(50)]
        public string Status { get; set; }

        [Display(Name = "Fecha de vencimiento")]
        public DateTime? DueDate { get; set; }

        [Display(Name = "Fecha de creación")]
        public DateTime? CreatedAt { get; set; }

        [Display(Name = "Última modificación")]
        public DateTime? LastModified { get; set; }

        [Display(Name = "Modificado por")]
        [StringLength(255)]
        public string ModifiedBy { get; set; }

        [Display(Name = "Nombre del producto")]
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(80, ErrorMessage = "El nombre del producto no puede superar los 80 caracteres.")]
        public string ProductName { get; set; }

        [Display(Name = "Descripción del producto")]
        [StringLength(200, ErrorMessage = "La descripción del producto no puede superar los 200 caracteres.")]
        public string ProductDescription { get; set; }

        [Display(Name = "Categoría")]
        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [StringLength(80, ErrorMessage = "La categoría no puede superar los 80 caracteres.")]
        public string CategoryName { get; set; }

        [Display(Name = "Proveedor")]
        [Required(ErrorMessage = "El proveedor es obligatorio.")]
        [StringLength(80, ErrorMessage = "El proveedor no puede superar los 80 caracteres.")]
        public string SupplierName { get; set; }

        [Display(Name = "Precio unitario")]
        [Required(ErrorMessage = "El precio unitario es obligatorio.")]
        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El precio unitario debe estar entre 0 y 99999999.99.")]
        public decimal? UnitPrice { get; set; }

        [Display(Name = "Unidades en existencia")]
        [Required(ErrorMessage = "Las unidades en existencia son obligatorias.")]
        [Range(0, int.MaxValue, ErrorMessage = "Las unidades en existencia deben ser un número entero mayor o igual a 0.")]
        public int? UnitsInStock { get; set; }

        [Display(Name = "Calificación")]
        [Range(typeof(decimal), "0", "9.99", ErrorMessage = "La calificación debe estar entre 0 y 9.99.")]
        public decimal? Rating { get; set; }

        [Display(Name = "Producto generado")]
        public int? ProductID { get; set; }

        [Display(Name = "Inventario generado")]
        public int? InventoryID { get; set; }

        [Display(Name = "Error")]
        [StringLength(160)]
        public string ErrorMessage { get; set; }
    }
}
