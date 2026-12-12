using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Seguridad;
using CasoPractico2.Abstracciones.Modelos.Seguridad;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Seguridad
{
    public class UserAD : IUserAD
    {
        private readonly Contexto _elContexto;

        public UserAD()
        {
            _elContexto = new Contexto();
        }

        public List<UserDto> Obtener()
        {
            return (from e in _elContexto.Users
                    orderby e.UserID
                    select new UserDto
                    {
                        UserID = e.UserID,
                        Username = e.Username,
                        Email = e.Email,
                        PasswordHash = e.PasswordHash,
                        RoleID = e.RoleID,
                        IsActive = e.IsActive,
                        CreatedAt = e.CreatedAt,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy,
                        LastModifiedBy = e.LastModifiedBy
                    }).ToList();
        }

        public UserDto ObtenerPorId(int id)
        {
            return (from e in _elContexto.Users
                    where e.UserID == id
                    select new UserDto
                    {
                        UserID = e.UserID,
                        Username = e.Username,
                        Email = e.Email,
                        PasswordHash = e.PasswordHash,
                        RoleID = e.RoleID,
                        IsActive = e.IsActive,
                        CreatedAt = e.CreatedAt,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy,
                        LastModifiedBy = e.LastModifiedBy
                    }).FirstOrDefault();
        }

        public int Agregar(UserDto elDto)
        {
            UserEntidad laEntidad = ConvertirAEntidad(elDto);
            _elContexto.Users.Add(laEntidad);
            return _elContexto.SaveChanges();
        }

        public int Editar(UserDto elDto)
        {
            UserEntidad laEntidad = _elContexto.Users.Find(elDto.UserID);
            if (laEntidad == null)
            {
                return 0;
            }
            laEntidad.Username = elDto.Username;
            laEntidad.Email = elDto.Email;
            laEntidad.PasswordHash = elDto.PasswordHash;
            laEntidad.RoleID = elDto.RoleID;
            laEntidad.IsActive = elDto.IsActive;
            if (elDto.CreatedAt.HasValue)
            {
                laEntidad.CreatedAt = elDto.CreatedAt.Value;
            }
            laEntidad.LastModified = elDto.LastModified;
            laEntidad.ModifiedBy = elDto.ModifiedBy;
            laEntidad.LastModifiedBy = elDto.LastModifiedBy;
            return _elContexto.SaveChanges();
        }

        public int Eliminar(int id)
        {
            UserEntidad laEntidad = _elContexto.Users.Find(id);
            if (laEntidad == null)
            {
                return 0;
            }
            _elContexto.Users.Remove(laEntidad);
            return _elContexto.SaveChanges();
        }

        private UserEntidad ConvertirAEntidad(UserDto elDto)
        {
            return new UserEntidad
            {
                Username = elDto.Username,
                Email = elDto.Email,
                PasswordHash = elDto.PasswordHash,
                RoleID = elDto.RoleID,
                IsActive = elDto.IsActive,
                CreatedAt = elDto.CreatedAt,
                LastModified = elDto.LastModified,
                ModifiedBy = elDto.ModifiedBy,
                LastModifiedBy = elDto.LastModifiedBy
            };
        }
    }
}
