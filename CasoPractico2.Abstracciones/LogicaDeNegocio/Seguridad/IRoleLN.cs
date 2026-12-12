using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Seguridad;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad
{
    public interface IRoleLN
    {
        List<RoleDto> Obtener();
        RoleDto ObtenerPorId(int id);
        bool Agregar(RoleDto elDto);
        bool Editar(RoleDto elDto);
        bool Eliminar(int id);
    }
}
