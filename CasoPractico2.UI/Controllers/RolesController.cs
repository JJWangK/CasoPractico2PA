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
    public class RolesController : Controller
    {
        private readonly IRoleLN _roleLN;

        public RolesController()
        {
            _roleLN = new RoleLN();
        }

        public ActionResult Index()
        {
            List<RoleDto> laLista = _roleLN.Obtener();
            return View(laLista);
        }

        public ActionResult Details(int id)
        {
            RoleDto elDto = _roleLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create()
        {
            return View(new RoleDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create(RoleDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(elDto);
                }
                if (_roleLN.Agregar(elDto))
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
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(int id)
        {
            RoleDto elDto = _roleLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            return View(elDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(RoleDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(elDto);
                }
                if (_roleLN.Editar(elDto))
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
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Delete(int id)
        {
            RoleDto elDto = _roleLN.ObtenerPorId(id);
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
                if (_roleLN.Eliminar(id))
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
    }
}
