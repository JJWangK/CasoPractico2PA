using System.Linq;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace CasoPractico2.UI.Models
{

    public static class SeedData
    {
        public static void Initialize()
        {
            using (var contexto = new ApplicationDbContext())
            {
                var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(contexto));
                var userManager = new ApplicationUserManager(new UserStore<ApplicationUser>(contexto));

                foreach (var rol in new[] { "Administrator", "Manager", "User" })
                {
                    if (!roleManager.RoleExists(rol))
                    {
                        roleManager.Create(new IdentityRole(rol));
                    }
                }

                CrearUsuario(userManager, "admin@productdb.com", "Admin123!", "Administrator");
                CrearUsuario(userManager, "manager@productdb.com", "Manager123!", "Manager");
                CrearUsuario(userManager, "user@productdb.com", "User123!", "User");
            }
        }

        private static void CrearUsuario(ApplicationUserManager userManager, string correo, string contrasena, string rol)
        {
            var usuario = userManager.FindByEmail(correo);
            if (usuario == null)
            {
                usuario = new ApplicationUser
                {
                    UserName = correo,
                    Email = correo,
                    EmailConfirmed = true
                };
                var resultado = userManager.Create(usuario, contrasena);
                if (!resultado.Succeeded)
                {
                    return;
                }
            }

            if (!userManager.IsInRole(usuario.Id, rol))
            {
                userManager.AddToRole(usuario.Id, rol);
            }
        }
    }
}
