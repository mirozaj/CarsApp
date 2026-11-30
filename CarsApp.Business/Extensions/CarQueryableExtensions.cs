using CarsApp.Business.BusinessObjects;

namespace CarsApp.Business.Extensions
{
    internal static class CarQueryableExtensions
    {
        public static IEnumerable<Car> WhereSalesDateIsWeekend(this IEnumerable<Car> cars)
        {
            ArgumentNullException.ThrowIfNull(cars);

            return cars.Where(car =>
                car.SaleDate.DayOfWeek == DayOfWeek.Saturday ||
                car.SaleDate.DayOfWeek == DayOfWeek.Sunday);
        }
    }
}
