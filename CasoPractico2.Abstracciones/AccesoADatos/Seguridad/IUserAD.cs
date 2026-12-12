using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Seguridad;

namespace CasoPractico2.Abstracciones.AccesoADatos.Seguridad
{
    public interface IUserAD
    {
        List<UserDto> Obtener();
        UserDto ObtenerPorId(int id);
        int Agregar(UserDto elDto);
        int Editar(UserDto elDto);
        int Eliminar(int id);
    }
}
