using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Seguridad
{
    public class RoleAD : IRoleAD
    {
        private readonly Contexto _elContexto;

        public RoleAD()
        {
            _elContexto = new Contexto();
        }

        public List<RoleDto> Obtener()
        {
            return (from e in _elContexto.Roles
                    orderby e.RoleID
                    select new RoleDto
                    {
                        RoleID = e.RoleID,
                        RoleName = e.RoleName
                    }).ToList();
        }

        public RoleDto ObtenerPorId(int id)
        {
            return (from e in _elContexto.Roles
                    where e.RoleID == id
                    select new RoleDto
                    {
                        RoleID = e.RoleID,
                        RoleName = e.RoleName
                    }).FirstOrDefault();
        }

        public int Agregar(RoleDto elDto)
        {
            RoleEntidad laEntidad = ConvertirAEntidad(elDto);
            _elContexto.Roles.Add(laEntidad);
            return _elContexto.SaveChanges();
        }

        public int Editar(RoleDto elDto)
        {
            RoleEntidad laEntidad = _elContexto.Roles.Find(elDto.RoleID);
            if (laEntidad == null)
            {
                return 0;
            }
            laEntidad.RoleName = elDto.RoleName;
            return _elContexto.SaveChanges();
        }

        public int Eliminar(int id)
        {
            RoleEntidad laEntidad = _elContexto.Roles.Find(id);
            if (laEntidad == null)
            {
                return 0;
            }
            _elContexto.Roles.Remove(laEntidad);
            return _elContexto.SaveChanges();
        }

        private RoleEntidad ConvertirAEntidad(RoleDto elDto)
        {
            return new RoleEntidad
            {
                RoleName = elDto.RoleName
            };
        }
    }
}
