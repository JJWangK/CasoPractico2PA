using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Catalogo;
using CasoPractico2.Abstracciones.Modelos.Catalogo;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Catalogo
{
    public class SupplierAD : ISupplierAD
    {
        private readonly Contexto _elContexto;

        public SupplierAD()
        {
            _elContexto = new Contexto();
        }

        public List<SupplierDto> Obtener()
        {
            return (from e in _elContexto.Suppliers
                    orderby e.SupplierID
                    select new SupplierDto
                    {
                        SupplierID = e.SupplierID,
                        SupplierName = e.SupplierName,
                        ContactName = e.ContactName,
                        ContactTitle = e.ContactTitle,
                        Phone = e.Phone,
                        Address = e.Address,
                        City = e.City,
                        Country = e.Country,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy
                    }).ToList();
        }

        public SupplierDto ObtenerPorId(int id)
        {
            return (from e in _elContexto.Suppliers
                    where e.SupplierID == id
                    select new SupplierDto
                    {
                        SupplierID = e.SupplierID,
                        SupplierName = e.SupplierName,
                        ContactName = e.ContactName,
                        ContactTitle = e.ContactTitle,
                        Phone = e.Phone,
                        Address = e.Address,
                        City = e.City,
                        Country = e.Country,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy
                    }).FirstOrDefault();
        }

        public int Agregar(SupplierDto elDto)
        {
            SupplierEntidad laEntidad = ConvertirAEntidad(elDto);
            _elContexto.Suppliers.Add(laEntidad);
            return _elContexto.SaveChanges();
        }

        public int Editar(SupplierDto elDto)
        {
            SupplierEntidad laEntidad = _elContexto.Suppliers.Find(elDto.SupplierID);
            if (laEntidad == null)
            {
                return 0;
            }
            laEntidad.SupplierName = elDto.SupplierName;
            laEntidad.ContactName = elDto.ContactName;
            laEntidad.ContactTitle = elDto.ContactTitle;
            laEntidad.Phone = elDto.Phone;
            laEntidad.Address = elDto.Address;
            laEntidad.City = elDto.City;
            laEntidad.Country = elDto.Country;
            laEntidad.LastModified = elDto.LastModified;
            laEntidad.ModifiedBy = elDto.ModifiedBy;
            return _elContexto.SaveChanges();
        }

        public int Eliminar(int id)
        {
            SupplierEntidad laEntidad = _elContexto.Suppliers.Find(id);
            if (laEntidad == null)
            {
                return 0;
            }
            _elContexto.Suppliers.Remove(laEntidad);
            return _elContexto.SaveChanges();
        }

        private SupplierEntidad ConvertirAEntidad(SupplierDto elDto)
        {
            return new SupplierEntidad
            {
                SupplierName = elDto.SupplierName,
                ContactName = elDto.ContactName,
                ContactTitle = elDto.ContactTitle,
                Phone = elDto.Phone,
                Address = elDto.Address,
                City = elDto.City,
                Country = elDto.Country,
                LastModified = elDto.LastModified,
                ModifiedBy = elDto.ModifiedBy
            };
        }
    }
}
