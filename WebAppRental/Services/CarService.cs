using System.Collections.Generic;
using System.Linq;
using WebAppRental.Models;

namespace WebAppRental.Services
{
    public class CarService : ICarService
    {
        private static readonly List<Car> _cars = new();

        public IEnumerable<Car> GetAvailableCars() => _cars.Where(c => c.IsAvailable);

        // Остальные методы остаются без изменений
        public void AddCar(Car car) => _cars.Add(car);

        public bool RentCar(string regNumber)
        {
            var car = _cars.FirstOrDefault(c => c.RegistrationNumber == regNumber);
            if (car == null || !car.IsAvailable) return false;

            car.IsAvailable = false;
            return true;
        }



    };
}
