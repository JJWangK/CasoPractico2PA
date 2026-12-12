using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Catalogo;
using CasoPractico2.Abstracciones.Modelos.Catalogo;
using CasoPractico2.Abstracciones.AccesoADatos.Catalogo;
using CasoPractico2.AccesoADatos.Catalogo;
using CasoPractico2.Abstracciones.LogicaDeNegocio.General.Fechas;
using CasoPractico2.LogicaDeNegocio.General.Fechas;

namespace CasoPractico2.LogicaDeNegocio.Catalogo
{
    public class SupplierLN : ISupplierLN
    {
        private readonly ISupplierAD _supplierAD;
        private readonly IFechasLN _fechasLN;

        public SupplierLN()
        {
            _supplierAD = new SupplierAD();
            _fechasLN = new FechasLN();
        }

        public List<SupplierDto> Obtener()
        {
            try
            {
                return _supplierAD.Obtener().OrderBy(x => x.SupplierName).ToList();
            }
            catch
            {
                return new List<SupplierDto>();
            }
        }

        public SupplierDto ObtenerPorId(int id)
        {
            try
            {
                return _supplierAD.ObtenerPorId(id);
            }
            catch
            {
                return null;
            }
        }

        public bool Agregar(SupplierDto elDto)
        {
            try
            {
                elDto.LastModified = _fechasLN.ObtenerFechaActual();
                return _supplierAD.Agregar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Editar(SupplierDto elDto)
        {
            try
            {
                elDto.LastModified = _fechasLN.ObtenerFechaActual();
                return _supplierAD.Editar(elDto) > 0;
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
                return _supplierAD.Eliminar(id) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
