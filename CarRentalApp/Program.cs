using System;
using System.Collections.Generic;
using System.Linq;

namespace CarRentalService
{
    class Program
    {
        static void Main(string[] args)
        {
            var carService = new CarService();
            var clientService = new ClientService();
            var rentalService = new RentalService(carService, clientService);

            // Добавление тестовых данных
            carService.AddCar(new Car
            {
                RegistrationNumber = "AA1234BB",
                PassengerCapacity = 5,
                Year = 2020,
                InsuranceCost = 5000
            });

            clientService.AddClient(new Client
            {
                FirstName = "Иван",
                LastName = "Петров",
                DriverLicense = "AB123456"
            });

            // Пример использования
            var availableCars = carService.SearchCars(passengers: 4, year: 2020);
            Console.WriteLine("Доступные автомобили:");
            foreach (var car in availableCars)
            {
                Console.WriteLine($"{car.RegistrationNumber} ({car.Year})");
            }
        }
    }
}