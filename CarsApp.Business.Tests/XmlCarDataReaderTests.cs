using CarsApp.Business.Xml;
using System.IO;

namespace CarsApp.Business.Tests;

[TestClass]
public sealed class XmlCarDataReaderTests
{
    [TestMethod]
    public void Read_ValidXml_ReturnsDeserializedCarData()
    {
        const string xml = "<CarData><Car Name=\"Fabia\" SaleDate=\"2026-11-28\" Price=\"100\" Vat=\"20\" /></CarData>";
        var fileName = CreateXmlFile(xml);

        try
        {
            var result = new XmlCarDataReader().Read(fileName);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Items.Count);
            Assert.AreEqual("Fabia", result.Items[0].Name);
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    [TestMethod]
    public void Read_InvalidXml_ThrowsWithValidationErrors()
    {
        const string xml = "<CarData><Car Name=\"Fabia\" SaleDate=\"2026-11-28\" Price=\"invalid\" Vat=\"20\" /></CarData>";
        var fileName = CreateXmlFile(xml);

        try
        {
            var exception = Assert.ThrowsExactly<InvalidDataException>(
                () => new XmlCarDataReader().Read(fileName));

            Assert.Contains("Price", exception.Message);
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    private static string CreateXmlFile(string xml)
    {
        var fileName = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.xml");
        File.WriteAllText(fileName, xml);
        return fileName;
    }
}
