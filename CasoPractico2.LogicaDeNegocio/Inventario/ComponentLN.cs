using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Inventario;
using CasoPractico2.Abstracciones.Modelos.Inventario;
using CasoPractico2.Abstracciones.AccesoADatos.Inventario;
using CasoPractico2.AccesoADatos.Inventario;

namespace CasoPractico2.LogicaDeNegocio.Inventario
{
    public class ComponentLN : IComponentLN
    {
        private readonly IComponentAD _componentAD;

        public ComponentLN()
        {
            _componentAD = new ComponentAD();
        }

        public List<ComponentDto> Obtener()
        {
            try
            {
                return _componentAD.Obtener().OrderBy(x => x.name).ToList();
            }
            catch
            {
                return new List<ComponentDto>();
            }
        }

        public ComponentDto ObtenerPorId(decimal id)
        {
            try
            {
                return _componentAD.ObtenerPorId(id);
            }
            catch
            {
                return null;
            }
        }

        public bool Agregar(ComponentDto elDto)
        {
            try
            {
                return _componentAD.Agregar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Editar(ComponentDto elDto)
        {
            try
            {
                return _componentAD.Editar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(decimal id)
        {
            try
            {
                return _componentAD.Eliminar(id) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
