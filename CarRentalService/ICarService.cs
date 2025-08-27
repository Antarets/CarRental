using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalService
{

    public interface ICarService
    {
        IEnumerable<Car> GetAvailableCars();
        void AddCar(Car car);
        bool RentCar(string regNumber);
    }
}
