using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Inventario;
using CasoPractico2.Abstracciones.Modelos.Inventario;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Inventario
{
    public class InventoryAD : IInventoryAD
    {
        private readonly Contexto _elContexto;

        public InventoryAD()
        {
            _elContexto = new Contexto();
        }

        public List<InventoryDto> Obtener()
        {
            return (from e in _elContexto.Inventory
                    orderby e.InventoryID
                    select new InventoryDto
                    {
                        InventoryID = e.InventoryID,
                        ProductId = e.ProductId,
                        UnitPrice = e.UnitPrice,
                        UnitsInStock = e.UnitsInStock,
                        DateAdded = e.DateAdded,
                        LastUpdated = e.LastUpdated,
                        ModifiedBy = e.ModifiedBy
                    }).ToList();
        }

        public InventoryDto ObtenerPorId(int id)
        {
            return (from e in _elContexto.Inventory
                    where e.InventoryID == id
                    select new InventoryDto
                    {
                        InventoryID = e.InventoryID,
                        ProductId = e.ProductId,
                        UnitPrice = e.UnitPrice,
                        UnitsInStock = e.UnitsInStock,
                        DateAdded = e.DateAdded,
                        LastUpdated = e.LastUpdated,
                        ModifiedBy = e.ModifiedBy
                    }).FirstOrDefault();
        }

        public int Agregar(InventoryDto elDto)
        {
            InventoryEntidad laEntidad = ConvertirAEntidad(elDto);
            _elContexto.Inventory.Add(laEntidad);
            return _elContexto.SaveChanges();
        }

        public int Editar(InventoryDto elDto)
        {
            InventoryEntidad laEntidad = _elContexto.Inventory.Find(elDto.InventoryID);
            if (laEntidad == null)
            {
                return 0;
            }
            laEntidad.ProductId = elDto.ProductId;
            laEntidad.UnitPrice = elDto.UnitPrice;
            laEntidad.UnitsInStock = elDto.UnitsInStock;
            if (elDto.DateAdded.HasValue)
            {
                laEntidad.DateAdded = elDto.DateAdded.Value;
            }
            laEntidad.LastUpdated = elDto.LastUpdated;
            laEntidad.ModifiedBy = elDto.ModifiedBy;
            return _elContexto.SaveChanges();
        }

        public int Eliminar(int id)
        {
            InventoryEntidad laEntidad = _elContexto.Inventory.Find(id);
            if (laEntidad == null)
            {
                return 0;
            }
            _elContexto.Inventory.Remove(laEntidad);
            return _elContexto.SaveChanges();
        }

        private InventoryEntidad ConvertirAEntidad(InventoryDto elDto)
        {
            return new InventoryEntidad
            {
                ProductId = elDto.ProductId,
                UnitPrice = elDto.UnitPrice,
                UnitsInStock = elDto.UnitsInStock,
                DateAdded = elDto.DateAdded,
                LastUpdated = elDto.LastUpdated,
                ModifiedBy = elDto.ModifiedBy
            };
        }
    }
}
