using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad;
using CasoPractico2.LogicaDeNegocio.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;

namespace CasoPractico2.UI.Controllers
{
    [Authorize]
    public class UserRolesController : Controller
    {
        private readonly IUserRoleLN _userRoleLN;

        public UserRolesController()
        {
            _userRoleLN = new UserRoleLN();
        }

        public ActionResult Index()
        {
            List<UserRoleDto> laLista = _userRoleLN.Obtener();
            return View(laLista);
        }

    }
}
