using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Operaciones;
using CasoPractico2.Abstracciones.Modelos.Operaciones;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Operaciones
{
    public class TaskAD : ITaskAD
    {
        private readonly Contexto _elContexto;

        public TaskAD()
        {
            _elContexto = new Contexto();
        }

        public List<TaskDto> Obtener()
        {
            return (from e in _elContexto.Tasks
                    orderby e.Id
                    select new TaskDto
                    {
                        Id = e.Id,
                        Name = e.Name,
                        Description = e.Description,
                        Status = e.Status,
                        DueDate = e.DueDate,
                        CreatedAt = e.CreatedAt,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy
                    }).ToList();
        }

        public TaskDto ObtenerPorId(int id)
        {
            return (from e in _elContexto.Tasks
                    where e.Id == id
                    select new TaskDto
                    {
                        Id = e.Id,
                        Name = e.Name,
                        Description = e.Description,
                        Status = e.Status,
                        DueDate = e.DueDate,
                        CreatedAt = e.CreatedAt,
                        LastModified = e.LastModified,
                        ModifiedBy = e.ModifiedBy
                    }).FirstOrDefault();
        }

        public TaskDto TomarSiguienteTarea(DateTime fechaActual)
        {
            using (var transaccion = _elContexto.Database.BeginTransaction())
            {
                TaskEntidad laEntidad = _elContexto.Tasks
                    .SqlQuery("SELECT TOP 1 * FROM Tasks WITH (UPDLOCK, ROWLOCK, READPAST) WHERE Status = 'new' AND (DueDate IS NULL OR DueDate <= @fechaActual) ORDER BY CreatedAt ASC, Id ASC", new SqlParameter("@fechaActual", fechaActual))
                    .FirstOrDefault();
                if (laEntidad == null)
                {
                    transaccion.Commit();
                    return null;
                }
                laEntidad.Status = "in progress";
                laEntidad.LastModified = fechaActual;
                _elContexto.SaveChanges();
                transaccion.Commit();
                return new TaskDto
                {
                    Id = laEntidad.Id,
                    Name = laEntidad.Name,
                    Description = laEntidad.Description,
                    Status = laEntidad.Status,
                    DueDate = laEntidad.DueDate,
                    CreatedAt = laEntidad.CreatedAt,
                    LastModified = laEntidad.LastModified,
                    ModifiedBy = laEntidad.ModifiedBy
                };
            }
        }

        public int Agregar(TaskDto elDto)
        {
            TaskEntidad laEntidad = ConvertirAEntidad(elDto);
            _elContexto.Tasks.Add(laEntidad);
            return _elContexto.SaveChanges();
        }

        public int Editar(TaskDto elDto)
        {
            TaskEntidad laEntidad = _elContexto.Tasks.Find(elDto.Id);
            if (laEntidad == null)
            {
                return 0;
            }
            laEntidad.Name = elDto.Name;
            laEntidad.Description = elDto.Description;
            laEntidad.Status = elDto.Status;
            laEntidad.DueDate = elDto.DueDate;
            if (elDto.CreatedAt.HasValue)
            {
                laEntidad.CreatedAt = elDto.CreatedAt.Value;
            }
            laEntidad.LastModified = elDto.LastModified;
            laEntidad.ModifiedBy = elDto.ModifiedBy;
            return _elContexto.SaveChanges();
        }

        public int Eliminar(int id)
        {
            TaskEntidad laEntidad = _elContexto.Tasks.Find(id);
            if (laEntidad == null)
            {
                return 0;
            }
            _elContexto.Tasks.Remove(laEntidad);
            return _elContexto.SaveChanges();
        }

        private TaskEntidad ConvertirAEntidad(TaskDto elDto)
        {
            return new TaskEntidad
            {
                Name = elDto.Name,
                Description = elDto.Description,
                Status = elDto.Status,
                DueDate = elDto.DueDate,
                CreatedAt = elDto.CreatedAt,
                LastModified = elDto.LastModified,
                ModifiedBy = elDto.ModifiedBy
            };
        }
    }
}
