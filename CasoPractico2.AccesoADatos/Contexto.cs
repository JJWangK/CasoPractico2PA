using CasoPractico2.AccesoADatos.Entidades;
using System.Data.Entity;

namespace CasoPractico2.AccesoADatos
{
    public class Contexto : DbContext
    {
        static Contexto()
        {
            Database.SetInitializer<Contexto>(null);
        }

        public Contexto() : base("name=Contexto")
        {
        }

        public DbSet<CategoryEntidad> Categories { get; set; }
        public DbSet<ProductEntidad> Products { get; set; }
        public DbSet<SupplierEntidad> Suppliers { get; set; }
        public DbSet<InventoryEntidad> Inventory { get; set; }
        public DbSet<ComponentEntidad> Components { get; set; }
        public DbSet<TaskEntidad> Tasks { get; set; }
        public DbSet<NotificationEntidad> Notifications { get; set; }
        public DbSet<RoleEntidad> Roles { get; set; }
        public DbSet<UserEntidad> Users { get; set; }
    }
}
