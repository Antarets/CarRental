using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalService
{
    // Сервис аренды
    public class RentalService
    {
        private readonly CarService carService;
        private readonly ClientService clientService;
        private Dictionary<string, string> rentals = new Dictionary<string, string>();

        public RentalService(CarService cs, ClientService cls)
        {
            carService = cs;
            clientService = cls;
        }

        public bool RentCar(string regNumber, string license)
        {
            var car = carService.GetAvailableCars()
                .FirstOrDefault(c => c.RegistrationNumber == regNumber);

            if (car == null) return false;

            car.IsAvailable = false;
            rentals[regNumber] = license;
            return true;
        }

        public bool ReturnCar(string regNumber)
        {
            if (!rentals.ContainsKey(regNumber)) return false;

            var car = carService.SearchCars()
                .FirstOrDefault(c => c.RegistrationNumber == regNumber);

            if (car == null) return false;

            car.IsAvailable = true;
            rentals.Remove(regNumber);
            return true;
        }
    }
}
