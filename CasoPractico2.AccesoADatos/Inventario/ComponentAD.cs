using System;
using System.Collections.Generic;
using System.Linq;
using CasoPractico2.Abstracciones.AccesoADatos.Inventario;
using CasoPractico2.Abstracciones.Modelos.Inventario;
using CasoPractico2.AccesoADatos.Entidades;

namespace CasoPractico2.AccesoADatos.Inventario
{
    public class ComponentAD : IComponentAD
    {
        private readonly Contexto _elContexto;

        public ComponentAD()
        {
            _elContexto = new Contexto();
        }

        public List<ComponentDto> Obtener()
        {
            return (from e in _elContexto.Components
                    orderby e.ID
                    select new ComponentDto
                    {
                        ID = e.ID,
                        name = e.name,
                        content = e.content
                    }).ToList();
        }

        public ComponentDto ObtenerPorId(decimal id)
        {
            return (from e in _elContexto.Components
                    where e.ID == id
                    select new ComponentDto
                    {
                        ID = e.ID,
                        name = e.name,
                        content = e.content
                    }).FirstOrDefault();
        }

        public int Agregar(ComponentDto elDto)
        {
            ComponentEntidad laEntidad = ConvertirAEntidad(elDto);
            _elContexto.Components.Add(laEntidad);
            return _elContexto.SaveChanges();
        }

        public int Editar(ComponentDto elDto)
        {
            ComponentEntidad laEntidad = _elContexto.Components.Find(elDto.ID);
            if (laEntidad == null)
            {
                return 0;
            }
            laEntidad.name = elDto.name;
            laEntidad.content = elDto.content;
            return _elContexto.SaveChanges();
        }

        public int Eliminar(decimal id)
        {
            ComponentEntidad laEntidad = _elContexto.Components.Find(id);
            if (laEntidad == null)
            {
                return 0;
            }
            _elContexto.Components.Remove(laEntidad);
            return _elContexto.SaveChanges();
        }

        private ComponentEntidad ConvertirAEntidad(ComponentDto elDto)
        {
            return new ComponentEntidad
            {
                name = elDto.name,
                content = elDto.content
            };
        }
    }
}
