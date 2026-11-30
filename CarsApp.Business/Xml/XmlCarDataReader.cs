using CarsApp.Business.BusinessObjects;
using CarsApp.Business.Interfaces;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.Xsl;

namespace CarsApp.Business.Xml
{
    public sealed class XmlCarDataReader : ICarDataReader
    {
        private const string ValidationStylesheetResourceName = "CarsApp.Business.Xml.CarDataValidation.xsl";
        private static readonly XslCompiledTransform ValidationTransform = LoadValidationTransform();

        public CarData? Read(string fileName)
        {
            Validate(fileName);

            var serializer = new XmlSerializer(typeof(CarData));
            using var reader = CreateXmlReader(fileName);
            return serializer.Deserialize(reader) as CarData;
        }

        private static void Validate(string fileName)
        {
            using var reader = CreateXmlReader(fileName);
            using var output = new StringWriter();
            ValidationTransform.Transform(reader, null, output);

            var errors = XDocument.Parse(output.ToString())
                .Descendants("Error")
                .Select(error => error.Value)
                .ToArray();

            if (errors.Length > 0)
            {
                throw new InvalidDataException(
                    "Vstupní XML neprošlo validací:" + Environment.NewLine +
                    string.Join(Environment.NewLine, errors.Select(error => $"- {error}")));
            }
        }

        private static XmlReader CreateXmlReader(string fileName)
        {
            return XmlReader.Create(fileName, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            });
        }

        private static XslCompiledTransform LoadValidationTransform()
        {
            using var stylesheet = typeof(XmlCarDataReader).Assembly
                .GetManifestResourceStream(ValidationStylesheetResourceName)
                ?? throw new InvalidOperationException(
                    $"Validační šablona {ValidationStylesheetResourceName} nebyla nalezena.");
            using var reader = XmlReader.Create(stylesheet, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            });

            var transform = new XslCompiledTransform();
            transform.Load(reader, new XsltSettings(enableDocumentFunction: false, enableScript: false), null);
            return transform;
        }
    }
}
