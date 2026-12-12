using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.Abstracciones.AccesoADatos.Seguridad;
using CasoPractico2.AccesoADatos.Seguridad;

namespace CasoPractico2.LogicaDeNegocio.Seguridad
{
    public class RoleLN : IRoleLN
    {
        private readonly IRoleAD _roleAD;

        public RoleLN()
        {
            _roleAD = new RoleAD();
        }

        public List<RoleDto> Obtener()
        {
            try
            {
                return _roleAD.Obtener().OrderBy(x => x.RoleName).ToList();
            }
            catch
            {
                return new List<RoleDto>();
            }
        }

        public RoleDto ObtenerPorId(int id)
        {
            try
            {
                return _roleAD.ObtenerPorId(id);
            }
            catch
            {
                return null;
            }
        }

        public bool Agregar(RoleDto elDto)
        {
            try
            {
                return _roleAD.Agregar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Editar(RoleDto elDto)
        {
            try
            {
                return _roleAD.Editar(elDto) > 0;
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
                return _roleAD.Eliminar(id) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
