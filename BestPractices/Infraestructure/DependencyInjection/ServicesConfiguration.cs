using Best_Practices.Controllers;
using Best_Practices.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.Infraestructure.DependencyInjection
{
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Dependency Inversion Principle:
            // El controlador dependerá de la abstracción IVehicleRepository,
            // no de una implementación concreta.
            //
            // Repository Pattern:
            // Se registra MyVehiclesRepository como repositorio en memoria,
            // útil mientras la base de datos todavía no está lista.
            //
            // Se usa Singleton para mantener los vehículos agregados
            // durante la ejecución de la aplicación.
            services.AddSingleton<IVehicleRepository, MyVehiclesRepository>();
        }
    }
}