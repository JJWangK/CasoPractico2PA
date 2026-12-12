using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Catalogo;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Inventario;
using CasoPractico2.Abstracciones.Modelos.Catalogo;
using CasoPractico2.LogicaDeNegocio.Catalogo;
using CasoPractico2.LogicaDeNegocio.Inventario;

namespace CasoPractico2.UI.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly IProductLN _productLN;
        private readonly ICategoryLN _categoryLN;
        private readonly ISupplierLN _supplierLN;
        private readonly IInventoryLN _inventoryLN;

        public ProductsController()
        {
            _productLN = new ProductLN();
            _categoryLN = new CategoryLN();
            _supplierLN = new SupplierLN();
            _inventoryLN = new InventoryLN();
        }

        public ActionResult Index()
        {
            List<ProductDto> laLista = _productLN.Obtener();
            return View(laLista);
        }

        public ActionResult Details(int id)
        {
            ProductDto elDto = _productLN.ObtenerPorId(id);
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
            return View(new ProductDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create(ProductDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    CargarListas();
                    return View(elDto);
                }
                if (_productLN.Agregar(elDto))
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
            ProductDto elDto = _productLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            CargarListas(elDto.CategoryID, elDto.SupplierID, elDto.InventoryID);
            return View(elDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(ProductDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    CargarListas(elDto.CategoryID, elDto.SupplierID, elDto.InventoryID);
                    return View(elDto);
                }
                if (_productLN.Editar(elDto))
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
            CargarListas(elDto.CategoryID, elDto.SupplierID, elDto.InventoryID);
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Delete(int id)
        {
            ProductDto elDto = _productLN.ObtenerPorId(id);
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
                if (_productLN.Eliminar(id))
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

        private void CargarListas(object CategoryID = null, object SupplierID = null, object InventoryID = null)
        {
            ViewBag.CategoryID = new SelectList(_categoryLN.Obtener(), "CategoryID", "CategoryName", CategoryID);
            ViewBag.SupplierID = new SelectList(_supplierLN.Obtener(), "SupplierID", "SupplierName", SupplierID);
            ViewBag.InventoryID = new SelectList(_inventoryLN.Obtener(), "InventoryID", "InventoryID", InventoryID);
        }
    }
}
