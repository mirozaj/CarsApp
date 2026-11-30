using CarsApp.Business.BusinessObjects;
using CarsApp.Business.Extensions;
using CarsApp.Business.Interfaces;

namespace CarsApp.Business.Handlers
{
    public class CarDataHandler
    {
        private readonly ICarDataReader _carDataReader;

        public CarDataHandler(ICarDataReader carDataReader)
        {
            ArgumentNullException.ThrowIfNull(carDataReader);
            _carDataReader = carDataReader;
        }

        public CarResult GetWeekendCarsFromFile(string fileName)
        {
            var cars = _carDataReader.Read(fileName);

            if (cars == null)
            {
                return new CarResult();
            }

            var weekendCars = cars.Items
                .WhereSalesDateIsWeekend();

            var result = new CarResult
            {
                Rows = ProcessCars(weekendCars),
                CountOfAllRecords = cars.Items.Count
            };

            return result;
        }

        private static List<CarResultRow> ProcessCars(IEnumerable<Car> weekendCars)
        {
            return weekendCars
                .GroupBy(car => car.Name)
                .Select(group => new CarResultRow
                {
                    Name = group.Key,
                    Price = group.Sum(car => car.Price),
                    PriceInclVat = group.Sum(car => car.Price * (1 + car.Vat / 100))
                })
                .ToList();
        }
    }
}
