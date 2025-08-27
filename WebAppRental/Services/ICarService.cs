
using System.Collections.Generic;
using WebAppRental.Models;

namespace WebAppRental.Services
{
    public interface ICarService
    {
        IEnumerable<Car> GetAvailableCars(); 
        void AddCar(Car car);
        bool RentCar(string regNumber);
    }
}
