using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.UI.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace CasoPractico2.UI.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class SystemUsersController : Controller
    {
        private readonly ApplicationDbContext _elContexto;
        private readonly ApplicationUserManager _userManager;

        public SystemUsersController()
        {
            _elContexto = new ApplicationDbContext();
            _userManager = new ApplicationUserManager(new UserStore<ApplicationUser>(_elContexto));
        }

        public ActionResult Index()
        {
            List<SystemUserDto> laLista = _elContexto.Users
                .Select(u => new SystemUserDto
                {
                    Id = u.Id,
                    Email = u.Email,
                    UserName = u.UserName
                })
                .ToList();

            foreach (var usuario in laLista)
            {
                usuario.Roles = string.Join(", ", _userManager.GetRoles(usuario.Id));
            }

            return View(laLista);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _elContexto.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
