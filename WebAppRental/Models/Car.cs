using System.ComponentModel.DataAnnotations;

namespace WebAppRental.Models
{
    public class Car
    {
        [Required(ErrorMessage = "Обязательное поле")]
        [Display(Name = "Рег. номер")]
        public string RegistrationNumber { get; set; }

        [Required(ErrorMessage = "Обязательное поле")]
        [Range(1900, 2100, ErrorMessage = "Некорректный год")]
        [Display(Name = "Год выпуска")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Обязательное поле")]
        [Range(1, 10, ErrorMessage = "Мест должно быть от 1 до 10")]
        [Display(Name = "Количество мест")]
        public int PassengerCapacity { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}