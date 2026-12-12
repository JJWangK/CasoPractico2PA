using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using CasoPractico2.Abstracciones.LogicaDeNegocio.Operaciones;
using CasoPractico2.Abstracciones.Modelos.Operaciones;

namespace CasoPractico2.LogicaDeNegocio.Operaciones
{
    public static class ProcesadorTareas
    {
        private static readonly SemaphoreSlim _candado = new SemaphoreSlim(1, 1);

        public static async Task EjecutarContinuo(CancellationToken cancellationToken, int intervaloSegundos)
        {
            if (intervaloSegundos <= 0)
            {
                intervaloSegundos = 10;
            }
            while (!cancellationToken.IsCancellationRequested)
            {
                ProcesarSiguiente();
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(intervaloSegundos), cancellationToken);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }

        private static void ProcesarSiguiente()
        {
            if (!_candado.Wait(0))
            {
                return;
            }
            try
            {
                ITaskLN taskLN = new TaskLN();
                TaskDto tarea = taskLN.TomarSiguienteTarea();
                if (tarea == null)
                {
                    return;
                }
                try
                {
                    IProductoFactoryLN factory = new ProductoFactoryLN();
                    ResultadoProductoDto resultado = factory.Crear(tarea);
                    if (!taskLN.Completar(tarea, resultado.ProductID, resultado.InventoryID))
                    {
                        throw new InvalidOperationException("No se pudo actualizar la tarea a completed.");
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Error en la tarea #" + tarea.Id + " (" + tarea.Name + "): " + ex.Message;
                    try
                    {
                        taskLN.MarcarError(tarea, ex.Message);
                    }
                    catch (Exception marcaEx)
                    {
                        Trace.TraceError("No se pudo marcar la tarea " + tarea.Id + " como error: " + marcaEx.Message);
                    }
                    try
                    {
                        INotificationLN notificationLN = new NotificationLN();
                        notificationLN.Agregar(new NotificationDto
                        {
                            user_id = 1,
                            message = Truncar(mensaje, 255),
                            is_read = false
                        });
                    }
                    catch (Exception notificacionEx)
                    {
                        Trace.TraceError("No se pudo registrar la notificación de la tarea " + tarea.Id + ": " + notificacionEx.Message);
                    }
                    Trace.TraceError(mensaje);
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al procesar tareas en segundo plano: " + ex.Message);
            }
            finally
            {
                _candado.Release();
            }
        }

        private static string Truncar(string valor, int longitud)
        {
            if (string.IsNullOrEmpty(valor) || valor.Length <= longitud)
            {
                return valor;
            }
            return valor.Substring(0, longitud);
        }
    }
}
