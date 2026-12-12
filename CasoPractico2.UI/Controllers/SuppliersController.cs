using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Catalogo;
using CasoPractico2.LogicaDeNegocio.Catalogo;
using CasoPractico2.Abstracciones.Modelos.Catalogo;

namespace CasoPractico2.UI.Controllers
{
    [Authorize]
    public class SuppliersController : Controller
    {
        private readonly ISupplierLN _supplierLN;

        public SuppliersController()
        {
            _supplierLN = new SupplierLN();
        }

        public ActionResult Index()
        {
            List<SupplierDto> laLista = _supplierLN.Obtener();
            return View(laLista);
        }

        public ActionResult Details(int id)
        {
            SupplierDto elDto = _supplierLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create()
        {
            return View(new SupplierDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create(SupplierDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(elDto);
                }
                if (_supplierLN.Agregar(elDto))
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
            SupplierDto elDto = _supplierLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            return View(elDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(SupplierDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(elDto);
                }
                if (_supplierLN.Editar(elDto))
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
            SupplierDto elDto = _supplierLN.ObtenerPorId(id);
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
                if (_supplierLN.Eliminar(id))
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
