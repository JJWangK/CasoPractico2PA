using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.Abstracciones.AccesoADatos.Seguridad;
using CasoPractico2.AccesoADatos.Seguridad;
using CasoPractico2.Abstracciones.LogicaDeNegocio.General.Fechas;
using CasoPractico2.LogicaDeNegocio.General.Fechas;

namespace CasoPractico2.LogicaDeNegocio.Seguridad
{
    public class UserLN : IUserLN
    {
        private readonly IUserAD _userAD;
        private readonly IFechasLN _fechasLN;

        public UserLN()
        {
            _userAD = new UserAD();
            _fechasLN = new FechasLN();
        }

        public List<UserDto> Obtener()
        {
            try
            {
                return _userAD.Obtener().OrderBy(x => x.Username).ToList();
            }
            catch
            {
                return new List<UserDto>();
            }
        }

        public UserDto ObtenerPorId(int id)
        {
            try
            {
                return _userAD.ObtenerPorId(id);
            }
            catch
            {
                return null;
            }
        }

        public bool Agregar(UserDto elDto)
        {
            try
            {
                elDto.CreatedAt = _fechasLN.ObtenerFechaActual();
                elDto.LastModified = _fechasLN.ObtenerFechaActual();
                elDto.IsActive = true;
                return _userAD.Agregar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Editar(UserDto elDto)
        {
            try
            {
                elDto.LastModified = _fechasLN.ObtenerFechaActual();
                return _userAD.Editar(elDto) > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            try
            {
                return _userAD.Eliminar(id) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
