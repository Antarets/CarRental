using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalService
{

    // Базовый класс автомобиля
    public class Car
    {
        public string RegistrationNumber { get; set; }
        public int PassengerCapacity { get; set; }
        public double EngineVolume { get; set; }
        public int Mileage { get; set; }
        public int Year { get; set; }
        public decimal InsuranceCost { get; set; }
        public bool IsAvailable { get; set; } = true;
    }

}
