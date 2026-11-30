using CarsApp.Business.BusinessObjects;

namespace CarsApp.Business.Interfaces
{
    public interface ICarDataReader
    {
        CarData? Read(string fileName);
    }
}
