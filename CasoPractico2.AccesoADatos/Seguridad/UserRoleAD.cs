using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Seguridad
{
    public class UserRoleAD : IUserRoleAD
    {
        private readonly Contexto _elContexto;

        public UserRoleAD()
        {
            _elContexto = new Contexto();
        }

        public List<UserRoleDto> Obtener()
        {
            string consulta = "SELECT Id, RoldID, UserID FROM dbo.UserRoles";
            return _elContexto.Database.SqlQuery<UserRoleDto>(consulta).ToList();
        }
    }
}
