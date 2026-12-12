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
    public class ProductLN : IProductLN
    {
        private readonly IProductAD _productAD;
        private readonly IFechasLN _fechasLN;

        public ProductLN()
        {
            _productAD = new ProductAD();
            _fechasLN = new FechasLN();
        }

        public List<ProductDto> Obtener()
        {
            try
            {
                return _productAD.Obtener().OrderBy(x => x.ProductName).ToList();
            }
            catch
            {
                return new List<ProductDto>();
            }
        }

        public ProductDto ObtenerPorId(int id)
        {
            try
            {
                return _productAD.ObtenerPorId(id);
            }
            catch
            {
                return null;
            }
        }

        public bool Agregar(ProductDto elDto)
        {
            try
            {
                elDto.LastModified = _fechasLN.ObtenerFechaActual();
                elDto.CreatedBy = string.IsNullOrWhiteSpace(elDto.CreatedBy) ? "sistema" : elDto.CreatedBy;
                return _productAD.Agregar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Editar(ProductDto elDto)
        {
            try
            {
                elDto.LastModified = _fechasLN.ObtenerFechaActual();
                return _productAD.Editar(elDto) > 0;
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
                return _productAD.Eliminar(id) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
