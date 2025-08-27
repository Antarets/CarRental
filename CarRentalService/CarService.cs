using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalService
{

    // Сервис управления автомобилями
    // CarService.cs
    public class CarService : ICarService
    {
        private readonly List<Car> _cars = new();

        public IEnumerable<Car> GetAvailableCars() => _cars.Where(c => c.IsAvailable);

        public void AddCar(Car car) => _cars.Add(car);

        public bool RentCar(string regNumber)
        {
            var car = _cars.FirstOrDefault(c => c.RegistrationNumber == regNumber);
            if (car?.IsAvailable != true) return false;

            car.IsAvailable = false;
            return true;
        }

    }


}
