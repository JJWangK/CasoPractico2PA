using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using CasoPractico2.LogicaDeNegocio.Operaciones;

namespace CasoPractico2.UI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            try
            {
                CasoPractico2.UI.Models.SeedData.Initialize();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al inicializar datos: " + ex.Message);
            }

            try
            {
                int intervaloSegundos = 10;
                string intervaloConfig = ConfigurationManager.AppSettings["IntervaloProcesadorTareasSegundos"];
                if (!string.IsNullOrEmpty(intervaloConfig))
                {
                    int.TryParse(intervaloConfig, out intervaloSegundos);
                }
                if (intervaloSegundos <= 0)
                {
                    intervaloSegundos = 10;
                }
                HostingEnvironment.QueueBackgroundWorkItem(cancellationToken =>
                    ProcesadorTareas.EjecutarContinuo(cancellationToken, intervaloSegundos));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al iniciar el procesador de tareas: " + ex.Message);
            }
        }
        protected void Application_Error()
		{
			Exception exception = Server.GetLastError();
			try
			{
				System.IO.File.AppendAllText(
					Server.MapPath("~/App_Data/error.log"),
					DateTime.Now.ToString("o") + "  " + Request.RawUrl + Environment.NewLine + exception + Environment.NewLine + Environment.NewLine);
			}
			catch { }

			Response.Redirect("/Home/Error");
		}
	}
}
