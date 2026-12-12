using CasoPractico2.Abstracciones.Modelos.Operaciones;

namespace CasoPractico2.Abstracciones.LogicaDeNegocio.Operaciones
{
    public interface IProductoFactoryLN
    {
        ResultadoProductoDto Crear(TaskDto tarea);
    }
}
