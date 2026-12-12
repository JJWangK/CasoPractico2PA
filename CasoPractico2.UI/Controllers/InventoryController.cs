using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Catalogo;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Inventario;
using CasoPractico2.Abstracciones.Modelos.Inventario;
using CasoPractico2.LogicaDeNegocio.Catalogo;
using CasoPractico2.LogicaDeNegocio.Inventario;

namespace CasoPractico2.UI.Controllers
{
    [Authorize]
    public class InventoryController : Controller
    {
        private readonly IInventoryLN _inventoryLN;
        private readonly IProductLN _productLN;

        public InventoryController()
        {
            _inventoryLN = new InventoryLN();
            _productLN = new ProductLN();
        }

        public ActionResult Index()
        {
            List<InventoryDto> laLista = _inventoryLN.Obtener();
            return View(laLista);
        }

        public ActionResult Details(int id)
        {
            InventoryDto elDto = _inventoryLN.ObtenerPorId(id);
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
            return View(new InventoryDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create(InventoryDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    CargarListas();
                    return View(elDto);
                }
                if (_inventoryLN.Agregar(elDto))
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
            InventoryDto elDto = _inventoryLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            CargarListas(elDto.ProductId);
            return View(elDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(InventoryDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    CargarListas(elDto.ProductId);
                    return View(elDto);
                }
                if (_inventoryLN.Editar(elDto))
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
            CargarListas(elDto.ProductId);
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Delete(int id)
        {
            InventoryDto elDto = _inventoryLN.ObtenerPorId(id);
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
                if (_inventoryLN.Eliminar(id))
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

        private void CargarListas(object ProductId = null)
        {
            ViewBag.ProductId = new SelectList(_productLN.Obtener(), "ProductID", "ProductName", ProductId);
        }
    }
}
