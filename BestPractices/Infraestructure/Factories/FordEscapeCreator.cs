using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    public class FordEscapeCreator : Creator
    {
        public override Vehicle Create()
        {
            // Factory Method:
            // Esta clase encapsula la creación del nuevo modelo Ford Escape.
            // Así evitamos crear vehículos directamente dentro del controlador.

            var builder = new CarBuilder();

            // Builder Pattern:
            // Se reutiliza CarBuilder para aplicar propiedades por defecto
            // como el año actual y futuras propiedades del siguiente sprint.
            return builder
                .SetBrand("Ford")
                .SetModel("Escape")
                .SetColor("Red")
                .Build();
        }
    }
}