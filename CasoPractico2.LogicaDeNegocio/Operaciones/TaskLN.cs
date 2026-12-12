using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.Script.Serialization;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Operaciones;
using CasoPractico2.Abstracciones.Modelos.Operaciones;
using CasoPractico2.Abstracciones.AccesoADatos.Operaciones;
using CasoPractico2.AccesoADatos.Operaciones;
using CasoPractico2.Abstracciones.LogicaDeNegocio.General.Fechas;
using CasoPractico2.LogicaDeNegocio.General.Fechas;

namespace CasoPractico2.LogicaDeNegocio.Operaciones
{
    public class TaskLN : ITaskLN
    {
        private readonly ITaskAD _taskAD;
        private readonly IFechasLN _fechasLN;
        private static readonly JavaScriptSerializer _serializador = new JavaScriptSerializer();

        public TaskLN()
        {
            _taskAD = new TaskAD();
            _fechasLN = new FechasLN();
        }

        public List<TaskDto> Obtener()
        {
            try
            {
                List<TaskDto> laLista = _taskAD.Obtener().OrderBy(x => x.Id).ToList();
                foreach (TaskDto elDto in laLista)
                {
                    CargarDatosProducto(elDto);
                }
                return laLista;
            }
            catch
            {
                return new List<TaskDto>();
            }
        }

        public TaskDto ObtenerPorId(int id)
        {
            try
            {
                TaskDto elDto = _taskAD.ObtenerPorId(id);
                if (elDto != null)
                {
                    CargarDatosProducto(elDto);
                }
                return elDto;
            }
            catch
            {
                return null;
            }
        }

        public TaskDto TomarSiguienteTarea()
        {
            try
            {
                TaskDto elDto = _taskAD.TomarSiguienteTarea(_fechasLN.ObtenerFechaActual());
                if (elDto != null)
                {
                    CargarDatosProducto(elDto);
                }
                return elDto;
            }
            catch (Exception ex)
            {
                Trace.TraceError("No se pudo tomar la siguiente tarea: " + ex.Message);
                return null;
            }
        }

        public bool Agregar(TaskDto elDto)
        {
            try
            {
                elDto.CreatedAt = _fechasLN.ObtenerFechaActual();
                elDto.LastModified = elDto.CreatedAt;
                elDto.Status = "new";
                elDto.ProductID = null;
                elDto.InventoryID = null;
                elDto.ErrorMessage = null;
                if (string.IsNullOrWhiteSpace(elDto.Name))
                {
                    elDto.Name = "Crear producto: " + elDto.ProductName;
                }
                GuardarDatosProducto(elDto);
                if (!PayloadValido(elDto))
                {
                    return false;
                }
                return _taskAD.Agregar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Editar(TaskDto elDto)
        {
            try
            {
                elDto.LastModified = _fechasLN.ObtenerFechaActual();
                GuardarDatosProducto(elDto);
                if (!PayloadValido(elDto))
                {
                    return false;
                }
                return _taskAD.Editar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Completar(TaskDto tarea, int productId, int inventoryId)
        {
            try
            {
                tarea.Status = "completed";
                tarea.ProductID = productId;
                tarea.InventoryID = inventoryId;
                tarea.ErrorMessage = null;
                tarea.LastModified = _fechasLN.ObtenerFechaActual();
                GuardarDatosProducto(tarea);
                return _taskAD.Editar(tarea) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool MarcarError(TaskDto tarea, string error)
        {
            try
            {
                tarea.Status = "error";
                tarea.ErrorMessage = Truncar(error, 160);
                tarea.LastModified = _fechasLN.ObtenerFechaActual();
                GuardarDatosProducto(tarea);
                return _taskAD.Editar(tarea) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            try
            {
                return _taskAD.Eliminar(id) > 0;
            }
            catch
            {
                return false;
            }
        }

        private static void CargarDatosProducto(TaskDto elDto)
        {
            DatosProducto datos = Deserializar(elDto.Description);
            if (datos == null)
            {
                return;
            }
            elDto.ProductName = datos.ProductName;
            elDto.ProductDescription = datos.ProductDescription;
            elDto.CategoryName = datos.CategoryName;
            elDto.SupplierName = datos.SupplierName;
            elDto.UnitPrice = datos.UnitPrice;
            elDto.UnitsInStock = datos.UnitsInStock;
            elDto.Rating = datos.Rating;
            elDto.ProductID = datos.ProductID;
            elDto.InventoryID = datos.InventoryID;
            elDto.ErrorMessage = datos.ErrorMessage;
        }

        private static void GuardarDatosProducto(TaskDto elDto)
        {
            DatosProducto datos = new DatosProducto
            {
                ProductName = elDto.ProductName,
                ProductDescription = elDto.ProductDescription,
                CategoryName = elDto.CategoryName,
                SupplierName = elDto.SupplierName,
                UnitPrice = elDto.UnitPrice,
                UnitsInStock = elDto.UnitsInStock,
                Rating = elDto.Rating,
                ProductID = elDto.ProductID,
                InventoryID = elDto.InventoryID,
                ErrorMessage = elDto.ErrorMessage
            };
            elDto.Description = _serializador.Serialize(datos);
        }

        private static DatosProducto Deserializar(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }
            try
            {
                return _serializador.Deserialize<DatosProducto>(json);
            }
            catch
            {
                return null;
            }
        }

        private static bool PayloadValido(TaskDto elDto)
        {
            return !string.IsNullOrEmpty(elDto.Description) && elDto.Description.Length <= 1000;
        }

        private static string Truncar(string valor, int longitud)
        {
            if (string.IsNullOrEmpty(valor) || valor.Length <= longitud)
            {
                return valor;
            }
            return valor.Substring(0, longitud);
        }
    }

    public class DatosProducto
    {
        public DatosProducto()
        {
        }

        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string CategoryName { get; set; }
        public string SupplierName { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? UnitsInStock { get; set; }
        public decimal? Rating { get; set; }
        public int? ProductID { get; set; }
        public int? InventoryID { get; set; }
        public string ErrorMessage { get; set; }
    }
}
