using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using Calculator.Models;

namespace Calculator.Parsing;

public class XmlRequestParser
{
    private readonly InputFormatOptions _format;

    public XmlRequestParser(InputFormatOptions format)
    {
        _format = format;
    }
    public Operation Parse(string xml)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        using var stringReader = new StringReader(xml);
        using var reader = XmlReader.Create(stringReader, settings);

        var document = XDocument.Load(reader);
        var root = document.Root;
        if (root == null || root.Name != _format.RootName)
        {
            throw new ArgumentException(
                $"Expected a {_format.RootName} root element.");
        }

        var operations = root.Elements(_format.OperationName).ToList();

        if (operations.Count != 1)
        {
            throw new ArgumentException(
                $"Expected exactly one {_format.OperationName} element.");
        }

        return ParseOperation(operations[0]);
    }

    private Operation ParseOperation(XElement element)
    {
        string? id = element.Attribute("ID")?.Value;

        if (string.IsNullOrEmpty(id))
        {
            throw new ArgumentException("Operation ID is required.");
        }
        return new Operation
        {
            Id = id,

            Value = element.Elements(_format.ValueName)
                .Select(value => double.Parse(
                    value.Value,
                    CultureInfo.InvariantCulture))
                .ToList(),

            Operations = element.Elements(_format.OperationName)
                .Select(child => ParseOperation(child))
                .ToList()
        };
    }
}