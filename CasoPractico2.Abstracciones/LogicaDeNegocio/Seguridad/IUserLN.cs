using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Seguridad;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad
{
    public interface IUserLN
    {
        List<UserDto> Obtener();
        UserDto ObtenerPorId(int id);
        bool Agregar(UserDto elDto);
        bool Editar(UserDto elDto);
        bool Eliminar(int id);
    }
}
