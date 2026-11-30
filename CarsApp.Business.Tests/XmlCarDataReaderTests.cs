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
    [DynamicData(nameof(InvalidXmlCases))]
    public void Read_InvalidXml_ThrowsWithExpectedValidationError(string xml, string expectedError)
    {
        var fileName = CreateXmlFile(xml);

        try
        {
            var exception = Assert.ThrowsExactly<InvalidDataException>(
                () => new XmlCarDataReader().Read(fileName));

            Assert.Contains(expectedError, exception.Message);
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    public static IEnumerable<(string xml, string expectedError)> InvalidXmlCases =>
    [
        ("<root><element name=\"CarsApp\"><price>200</price></element></root>", "Kořenový element musí být CarData."),
        ("<CarData><Wheel>Round</Wheel><Hood>Black</Hood><Price>100</Price></CarData>", "Nepovolený element Wheel"),
        ("<CarData />", "alespoň jeden element Car"),
        ("<CarData><Car SaleDate=\"2026-11-28\" Price=\"100\" Vat=\"20\" /></CarData>", "atribut Name"),
        ("<CarData><Car Name=\"Fabia\" SaleDate=\"28.11.2026\" Price=\"100\" Vat=\"20\" /></CarData>", "datum ve formátu YYYY-MM-DD"),
        ("<CarData><Car Name=\"Fabia\" SaleDate=\"2026-11-28\" Price=\"-100\" Vat=\"20\" /></CarData>", "atribut Price"),
        ("<CarData><Car Name=\"Fabia\" SaleDate=\"2026-11-28\" Price=\"100\" Vat=\"101\" /></CarData>", "atribut Vat"),
        ("<CarData><Car Name=\"Fabia\" SaleDate=\"2026-11-28\" Price=\"invalid\" Vat=\"20\" /></CarData>", "atribut Price")
    ];

    private static string CreateXmlFile(string xml)
    {
        var fileName = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.xml");
        File.WriteAllText(fileName, xml);
        return fileName;
    }
}
