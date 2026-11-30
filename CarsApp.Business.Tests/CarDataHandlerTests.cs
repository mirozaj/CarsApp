using CarsApp.Business.BusinessObjects;
using CarsApp.Business.Handlers;
using CarsApp.Business.Interfaces;

namespace CarsApp.Business.Tests;

[TestClass]
public sealed class CarDataHandlerTests
{
    [TestMethod]
    public void GetWeekendCarsFromFile_ReturnsWeekendTotalsGroupedByCarName()
    {
        var data = new CarData
        {
            Items =
            [
                CreateCar("Octavia", new DateTime(2026, 11, 28), 100, 20),
                CreateCar("Octavia", new DateTime(2026, 11, 29), 50, 10),
                CreateCar("Fabia", new DateTime(2026, 11, 28), 80, 20),
                CreateCar("Octavia", new DateTime(2026, 11, 30), 999, 20)
            ]
        };
        var handler = new CarDataHandler(new FakeCarDataReader(data));

        var result = handler.GetWeekendCarsFromFile("cars.xml");

        Assert.AreEqual(4, result.CountOfAllRecords);
        Assert.AreEqual(2, result.Rows.Count);

        var Octavia = result.Rows.Single(row => row.Name == "Octavia");
        Assert.AreEqual(150, Octavia.Price);
        Assert.AreEqual(175, Octavia.PriceInclVat);

        var fabia = result.Rows.Single(row => row.Name == "Fabia");
        Assert.AreEqual(80, fabia.Price);
        Assert.AreEqual(96, fabia.PriceInclVat);
    }

    [TestMethod]
    public void GetWeekendCarsFromFile_ReturnsNoRowsWhenThereAreNoWeekendSales()
    {
        var data = new CarData
        {
            Items =
            [
                CreateCar("Octavia", new DateTime(2026, 11, 30), 100, 20)
            ]
        };
        var handler = new CarDataHandler(new FakeCarDataReader(data));

        var result = handler.GetWeekendCarsFromFile("cars.xml");

        Assert.AreEqual(1, result.CountOfAllRecords);
        Assert.AreEqual(0, result.Rows.Count);
    }

    private static Car CreateCar(string name, DateTime saleDate, double price, double vat)
    {
        return new Car
        {
            Name = name,
            SaleDate = saleDate,
            Price = price,
            Vat = vat
        };
    }

    private sealed class FakeCarDataReader(CarData data) : ICarDataReader
    {
        public CarData? Read(string fileName) => data;
    }
}
