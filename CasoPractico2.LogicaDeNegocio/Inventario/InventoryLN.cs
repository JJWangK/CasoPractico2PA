using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Inventario;
using CasoPractico2.Abstracciones.Modelos.Inventario;
using CasoPractico2.Abstracciones.AccesoADatos.Inventario;
using CasoPractico2.AccesoADatos.Inventario;
using CasoPractico2.Abstracciones.LogicaDeNegocio.General.Fechas;
using CasoPractico2.LogicaDeNegocio.General.Fechas;

namespace CasoPractico2.LogicaDeNegocio.Inventario
{
    public class InventoryLN : IInventoryLN
    {
        private readonly IInventoryAD _inventoryAD;
        private readonly IFechasLN _fechasLN;

        public InventoryLN()
        {
            _inventoryAD = new InventoryAD();
            _fechasLN = new FechasLN();
        }

        public List<InventoryDto> Obtener()
        {
            try
            {
                return _inventoryAD.Obtener().OrderBy(x => x.InventoryID).ToList();
            }
            catch
            {
                return new List<InventoryDto>();
            }
        }

        public InventoryDto ObtenerPorId(int id)
        {
            try
            {
                return _inventoryAD.ObtenerPorId(id);
            }
            catch
            {
                return null;
            }
        }

        public bool Agregar(InventoryDto elDto)
        {
            try
            {
                elDto.DateAdded = _fechasLN.ObtenerFechaActual();
                elDto.LastUpdated = _fechasLN.ObtenerFechaActual();
                return _inventoryAD.Agregar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Editar(InventoryDto elDto)
        {
            try
            {
                elDto.LastUpdated = _fechasLN.ObtenerFechaActual();
                return _inventoryAD.Editar(elDto) > 0;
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
                return _inventoryAD.Eliminar(id) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
