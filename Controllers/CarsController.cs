using Car_Rental_System.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Car_Rental_System.Controllers
{
    public class CarsController : Controller
    {
        private readonly ICarRepository _carRepository;
        private readonly IMemoryCache _memoryCache;

        public CarsController(
            ICarRepository carRepository,
            IMemoryCache memoryCache)
        {
            _carRepository = carRepository;
            _memoryCache = memoryCache;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCars()
        {
            const string cacheKey = "AllCars";

            var cars = await _memoryCache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5);

                    return await _carRepository.GetAllAsync();
                });

            return Json(cars);
        }
    }
}
