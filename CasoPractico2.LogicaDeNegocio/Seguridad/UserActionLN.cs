using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.Abstracciones.AccesoADatos.Seguridad;
using CasoPractico2.AccesoADatos.Seguridad;

namespace CasoPractico2.LogicaDeNegocio.Seguridad
{
    public class UserActionLN : IUserActionLN
    {
        private readonly IUserActionAD _userActionAD;

        public UserActionLN()
        {
            _userActionAD = new UserActionAD();
        }

        public List<UserActionDto> Obtener()
        {
            try
            {
                return _userActionAD.Obtener().OrderBy(x => x.Id).ToList();
            }
            catch
            {
                return new List<UserActionDto>();
            }
        }
    }
}
