using System.Xml.Serialization;

namespace CarsApp.Business.BusinessObjects
{
    [XmlRoot("CarData")]
    public class CarData
    {
        [XmlElement("Car")]
        public List<Car> Items { get; set; } = new List<Car>();
    }

    public class Car
    {
        [XmlAttribute]
        public required string Name { get; set; }

        [XmlAttribute]
        public DateTime SaleDate { get; set; }

        [XmlAttribute]
        public double Price { get; set; }

        [XmlAttribute]
        public double Vat { get; set; }
    }
}
