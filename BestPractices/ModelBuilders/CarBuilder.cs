using Best_Practices.Models;
using System;
using System.Collections.Generic;

namespace Best_Practices.ModelBuilders
{
    public class CarBuilder
    {
        private string Brand = "Ford";
        private string Model = "Mustang";
        private string Color = "Red";
        private int Year = DateTime.Now.Year;

        private readonly IDictionary<string, string> DefaultProperties;

        public CarBuilder()
        {
            DefaultProperties = new Dictionary<string, string>();

            // Propiedad por defecto inicial.
            // En el siguiente sprint se pueden agregar aquí las 20 propiedades solicitadas
            // sin modificar los controladores, factories ni modelos concretos.
            AddDefaultProperty("Source", "Default business configuration");
        }

        public CarBuilder SetBrand(string brand)
        {
            Brand = brand;
            return this;
        }

        public CarBuilder SetModel(string model)
        {
            Model = model;
            return this;
        }

        public CarBuilder SetColor(string color)
        {
            Color = color;
            return this;
        }

        public CarBuilder SetYear(int year)
        {
            Year = year;
            return this;
        }

        public CarBuilder AddDefaultProperty(string key, string value)
        {
            DefaultProperties[key] = value;
            return this;
        }

        public Car Build()
        {
            var car = new Car(Color, Brand, Model)
            {
                Year = Year,
                DefaultProperties = new Dictionary<string, string>(DefaultProperties)
            };

            return car;
        }
    }
}