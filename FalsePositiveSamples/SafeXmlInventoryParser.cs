using System.Xml;

namespace InventoryManagementApi.FalsePositiveSamples;

// Explicitly disables DTD processing and external entity resolution to prevent XXE.
public static class SafeXmlInventoryParser
{
    public static string ReadRootElementName(string untrustedXml)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        using var stringReader = new StringReader(untrustedXml);
        using var xmlReader = XmlReader.Create(stringReader, settings);
        xmlReader.MoveToContent();
        return xmlReader.Name;
    }
}