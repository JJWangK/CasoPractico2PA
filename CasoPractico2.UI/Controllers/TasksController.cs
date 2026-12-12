using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Operaciones;
using CasoPractico2.LogicaDeNegocio.Operaciones;
using CasoPractico2.Abstracciones.Modelos.Operaciones;

namespace CasoPractico2.UI.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ITaskLN _taskLN;

        public TasksController()
        {
            _taskLN = new TaskLN();
        }

        public ActionResult Index()
        {
            List<TaskDto> laLista = _taskLN.Obtener();
            return View(laLista);
        }

        public ActionResult Details(int id)
        {
            TaskDto elDto = _taskLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create()
        {
            return View(new TaskDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create(TaskDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(elDto);
                }
                elDto.ModifiedBy = User.Identity.Name;
                if (_taskLN.Agregar(elDto))
                {
                    TempData["Exito"] = "La tarea se creó y se procesará en segundo plano.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "No fue posible guardar la tarea. Verifique que los datos del producto no excedan el espacio disponible.");
            }
            catch
            {
                ModelState.AddModelError("", "Ocurrió un error inesperado al guardar la tarea.");
            }
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(int id)
        {
            TaskDto elDto = _taskLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            if (elDto.Status != "new")
            {
                TempData["Error"] = "Solo se pueden editar tareas en estado new.";
                return RedirectToAction("Index");
            }
            return View(elDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(TaskDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(elDto);
                }
                TaskDto existente = _taskLN.ObtenerPorId(elDto.Id);
                if (existente == null)
                {
                    return HttpNotFound();
                }
                if (existente.Status != "new")
                {
                    TempData["Error"] = "Solo se pueden editar tareas en estado new.";
                    return RedirectToAction("Index");
                }
                existente.Name = string.IsNullOrWhiteSpace(elDto.Name)
                    ? "Crear producto: " + elDto.ProductName
                    : elDto.Name;
                existente.ProductName = elDto.ProductName;
                existente.ProductDescription = elDto.ProductDescription;
                existente.CategoryName = elDto.CategoryName;
                existente.SupplierName = elDto.SupplierName;
                existente.UnitPrice = elDto.UnitPrice;
                existente.UnitsInStock = elDto.UnitsInStock;
                existente.Rating = elDto.Rating;
                existente.ModifiedBy = User.Identity.Name;
                if (_taskLN.Editar(existente))
                {
                    TempData["Exito"] = "La tarea se actualizó correctamente.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "No fue posible actualizar la tarea.");
            }
            catch
            {
                ModelState.AddModelError("", "Ocurrió un error inesperado al actualizar la tarea.");
            }
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Delete(int id)
        {
            TaskDto elDto = _taskLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            if (elDto.Status != "new")
            {
                TempData["Error"] = "Solo se pueden eliminar tareas en estado new.";
                return RedirectToAction("Index");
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
                TaskDto elDto = _taskLN.ObtenerPorId(id);
                if (elDto == null)
                {
                    TempData["Error"] = "La tarea no existe.";
                    return RedirectToAction("Index");
                }
                if (elDto.Status != "new")
                {
                    TempData["Error"] = "Solo se pueden eliminar tareas en estado new.";
                    return RedirectToAction("Index");
                }
                if (_taskLN.Eliminar(id))
                {
                    TempData["Exito"] = "La tarea se eliminó correctamente.";
                }
                else
                {
                    TempData["Error"] = "No fue posible eliminar la tarea.";
                }
            }
            catch
            {
                TempData["Error"] = "Ocurrió un error inesperado al eliminar la tarea.";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult Estados()
        {
            List<TaskDto> laLista = _taskLN.Obtener();
            var resultado = laLista.Select(t => new
            {
                t.Id,
                t.Status,
                LastModified = t.LastModified.HasValue ? t.LastModified.Value.ToString("dd/MM/yyyy HH:mm:ss") : "",
                t.ErrorMessage,
                StatusClass = ObtenerClaseEstado(t.Status)
            }).ToList();
            return Json(resultado, JsonRequestBehavior.AllowGet);
        }

        private static string ObtenerClaseEstado(string estado)
        {
            switch ((estado ?? string.Empty).ToLowerInvariant())
            {
                case "completed":
                    return "bg-success";
                case "error":
                    return "bg-danger";
                case "in progress":
                    return "bg-warning text-dark";
                default:
                    return "bg-secondary";
            }
        }
    }
}
