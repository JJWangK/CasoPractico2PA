using CasoPractico2.Abstracciones.Modelos.Operaciones;

namespace CasoPractico2.Abstracciones.AccesoADatos.Operaciones
{
    public interface IProductoFactoryAD
    {
        ResultadoProductoDto Crear(ProductoCreacionDto datos);
    }
}
