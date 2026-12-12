using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Seguridad;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad
{
    public interface IUserActionLN
    {
        List<UserActionDto> Obtener();
    }
}
