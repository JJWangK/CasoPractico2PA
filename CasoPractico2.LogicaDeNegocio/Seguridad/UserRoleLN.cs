using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.Abstracciones.AccesoADatos.Seguridad;
using CasoPractico2.AccesoADatos.Seguridad;

namespace CasoPractico2.LogicaDeNegocio.Seguridad
{
    public class UserRoleLN : IUserRoleLN
    {
        private readonly IUserRoleAD _userRoleAD;

        public UserRoleLN()
        {
            _userRoleAD = new UserRoleAD();
        }

        public List<UserRoleDto> Obtener()
        {
            try
            {
                return _userRoleAD.Obtener().OrderBy(x => x.Id).ToList();
            }
            catch
            {
                return new List<UserRoleDto>();
            }
        }
    }
}
