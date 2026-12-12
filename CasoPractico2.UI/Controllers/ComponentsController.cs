using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Inventario;
using CasoPractico2.LogicaDeNegocio.Inventario;
using CasoPractico2.Abstracciones.Modelos.Inventario;

namespace CasoPractico2.UI.Controllers
{
    [Authorize]
    public class ComponentsController : Controller
    {
        private readonly IComponentLN _componentLN;

        public ComponentsController()
        {
            _componentLN = new ComponentLN();
        }

        public ActionResult Index()
        {
            List<ComponentDto> laLista = _componentLN.Obtener();
            return View(laLista);
        }

        public ActionResult Details(decimal id)
        {
            ComponentDto elDto = _componentLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create()
        {
            return View(new ComponentDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create(ComponentDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(elDto);
                }
                if (_componentLN.Agregar(elDto))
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
        public ActionResult Edit(decimal id)
        {
            ComponentDto elDto = _componentLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            return View(elDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(ComponentDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(elDto);
                }
                if (_componentLN.Editar(elDto))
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
        public ActionResult Delete(decimal id)
        {
            ComponentDto elDto = _componentLN.ObtenerPorId(id);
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
        public ActionResult DeleteConfirmed(decimal id)
        {
            try
            {
                if (_componentLN.Eliminar(id))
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
