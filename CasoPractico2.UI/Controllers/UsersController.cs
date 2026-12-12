using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.LogicaDeNegocio.Seguridad;

namespace CasoPractico2.UI.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly IUserLN _userLN;
        private readonly IRoleLN _roleLN;

        public UsersController()
        {
            _userLN = new UserLN();
            _roleLN = new RoleLN();
        }

        public ActionResult Index()
        {
            List<UserDto> laLista = _userLN.Obtener();
            return View(laLista);
        }

        public ActionResult Details(int id)
        {
            UserDto elDto = _userLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create()
        {
            CargarListas();
            return View(new UserDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create(UserDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    CargarListas();
                    return View(elDto);
                }
                if (_userLN.Agregar(elDto))
                {
                    TempData["Exito"] = "El registro se guardó correctamente.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "No fue posible guardar el registro.");
            }
            catch
            {
                ModelState.AddModelError("", "Ocurrió un error inesperado al guardar el registro.");
            }
            CargarListas();
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(int id)
        {
            UserDto elDto = _userLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            CargarListas(elDto.RoleID);
            return View(elDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(UserDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    CargarListas(elDto.RoleID);
                    return View(elDto);
                }
                if (_userLN.Editar(elDto))
                {
                    TempData["Exito"] = "El registro se actualizó correctamente.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "No fue posible actualizar el registro.");
            }
            catch
            {
                ModelState.AddModelError("", "Ocurrió un error inesperado al actualizar el registro.");
            }
            CargarListas(elDto.RoleID);
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Delete(int id)
        {
            UserDto elDto = _userLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            return View(elDto);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                if (_userLN.Eliminar(id))
                {
                    TempData["Exito"] = "El registro se eliminó correctamente.";
                }
                else
                {
                    TempData["Error"] = "No fue posible eliminar el registro.";
                }
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error inesperado al eliminar el registro.";
            }
            return RedirectToAction("Index");
        }

        private void CargarListas(object RoleID = null)
        {
            ViewBag.RoleID = new SelectList(_roleLN.Obtener(), "RoleID", "RoleName", RoleID);
        }
    }
}
