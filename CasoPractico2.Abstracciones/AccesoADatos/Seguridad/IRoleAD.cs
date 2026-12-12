using System;
using System.Collections.Generic;
using CasoPractico2.Abstracciones.Modelos.Seguridad;

namespace CasoPractico2.Abstracciones.AccesoADatos.Seguridad
{
    public interface IRoleAD
    {
        List<RoleDto> Obtener();
        RoleDto ObtenerPorId(int id);
        int Agregar(RoleDto elDto);
        int Editar(RoleDto elDto);
        int Eliminar(int id);
    }
}
