using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Operaciones;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Operaciones;
using CasoPractico2.LogicaDeNegocio.Seguridad;
using CasoPractico2.LogicaDeNegocio.Operaciones;

namespace CasoPractico2.UI.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly INotificationLN _notificationLN;
        private readonly IUserLN _userLN;

        public NotificationsController()
        {
            _notificationLN = new NotificationLN();
            _userLN = new UserLN();
        }

        public ActionResult Index()
        {
            List<NotificationDto> laLista = _notificationLN.Obtener();
            return View(laLista);
        }

        public ActionResult Details(int id)
        {
            NotificationDto elDto = _notificationLN.ObtenerPorId(id);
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
            return View(new NotificationDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Create(NotificationDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    CargarListas();
                    return View(elDto);
                }
                if (_notificationLN.Agregar(elDto))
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
            NotificationDto elDto = _notificationLN.ObtenerPorId(id);
            if (elDto == null)
            {
                return HttpNotFound();
            }
            CargarListas(elDto.user_id);
            return View(elDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Edit(NotificationDto elDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    CargarListas(elDto.user_id);
                    return View(elDto);
                }
                if (_notificationLN.Editar(elDto))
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
            CargarListas(elDto.user_id);
            return View(elDto);
        }

        [Authorize(Roles = "Administrator,Manager")]
        public ActionResult Delete(int id)
        {
            NotificationDto elDto = _notificationLN.ObtenerPorId(id);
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
                if (_notificationLN.Eliminar(id))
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

        private void CargarListas(object user_id = null)
        {
            ViewBag.user_id = new SelectList(_userLN.Obtener(), "UserID", "Username", user_id);
        }
    }
}
