using Best_Practices.Infraestructure.Singletons;
using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.Repositories
{
    public class MyVehiclesRepository : IVehicleRepository
    {
        private readonly VehicleCollection _memoryCollection;

        public MyVehiclesRepository()
        {
            // Repository Pattern:
            // Se usa una colección en memoria porque el esquema de base de datos aún no está listo.
            // Esto permite probar los casos de uso sin depender de una base de datos real.
            _memoryCollection = VehicleCollection.Instance;
        }

        public void AddVehicle(Vehicle vehicle)
        {
            // El controlador no conoce cómo se almacena el vehículo.
            // Solo llama al repositorio mediante la interfaz IVehicleRepository.
            _memoryCollection.Vehicles.Add(vehicle);
        }

        public Vehicle Find(string id)
        {
            // Buena práctica:
            // Se valida el identificador antes de buscar para evitar errores no controlados.
            if (!Guid.TryParse(id, out Guid vehicleId))
            {
                throw new Exception("Invalid vehicle id");
            }

            var vehicle = _memoryCollection.Vehicles.FirstOrDefault(v => v.ID.Equals(vehicleId));

            if (vehicle == null)
            {
                throw new Exception("Vehicle not found");
            }

            return vehicle;
        }

        public ICollection<Vehicle> GetVehicles()
        {
            // Devuelve los vehículos almacenados temporalmente en memoria.
            return _memoryCollection.Vehicles;
        }
    }
}