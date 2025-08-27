using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using WebAppRental.Models;
using WebAppRental.Services;
using System.Text.Json;


namespace WebAppRental.Controllers
{
    // CarsController.cs
    public class CarsController : Controller
    {

        private readonly ICarService _carService;

        public CarsController(ICarService carService)
        {
            _carService = carService;
        }

        public IActionResult Index()
        {
            var cars = _carService.GetAvailableCars();
            return View(cars);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Rent(string regNumber)
        {
            var result = _carService.RentCar(regNumber);
            TempData["Message"] = result ? "Автомобиль успешно арендован" : "Ошибка аренды";
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Car car)
        {
            if (!ModelState.IsValid)
            {
                return View(car); // Возврат с ошибками
            }

            _carService.AddCar(car);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Upload()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upload(IFormFile jsonFile)
        {
            if (jsonFile == null || jsonFile.Length == 0)
            {
                TempData["UploadMessage"] = "Файл не выбран или пуст.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var stream = jsonFile.OpenReadStream();
                var cars = JsonSerializer.Deserialize<List<Car>>(stream);

                foreach (var car in cars)
                {
                    _carService.AddCar(car);
                }

                TempData["Message"] = $"Успешно загружено {cars.Count} автомобилей.";
            }
            catch (JsonException)
            {
                TempData["UploadMessage"] = "Ошибка формата JSON.";
                return View();
            }
            catch (Exception)
            {
                TempData["UploadMessage"] = "Произошла ошибка при загрузке.";
                return View();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
