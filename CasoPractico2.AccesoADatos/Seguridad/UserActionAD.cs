using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Seguridad
{
    public class UserActionAD : IUserActionAD
    {
        private readonly Contexto _elContexto;

        public UserActionAD()
        {
            _elContexto = new Contexto();
        }

        public List<UserActionDto> Obtener()
        {
            string consulta = "SELECT Id, Name, Description FROM dbo.UserActions";
            return _elContexto.Database.SqlQuery<UserActionDto>(consulta).ToList();
        }
    }
}
