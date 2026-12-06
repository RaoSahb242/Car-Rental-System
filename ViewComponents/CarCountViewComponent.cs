using Car_Rental_System.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Car_Rental_System.ViewComponents
{
    public class CarCountViewComponent : ViewComponent
    {
        private readonly ICarRepository _carRepository;

        public CarCountViewComponent(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var cars = await _carRepository.GetAllAsync();

            int totalCars = cars.Count();

            return View(totalCars);
        }
    }
}