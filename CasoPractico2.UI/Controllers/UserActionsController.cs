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
    public class UserActionsController : Controller
    {
        private readonly IUserActionLN _userActionLN;

        public UserActionsController()
        {
            _userActionLN = new UserActionLN();
        }

        public ActionResult Index()
        {
            List<UserActionDto> laLista = _userActionLN.Obtener();
            return View(laLista);
        }

    }
}
