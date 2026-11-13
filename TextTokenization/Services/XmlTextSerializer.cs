using System.Xml;
using System.Xml.Serialization;
using TextTokenization.Model;
namespace TextTokenization.Services;

public static class XmlTextSerializer
{
    public static void Save(Text text, string path)
    {
        var settings = new XmlWriterSettings { Indent = true, Encoding = new System.Text.UTF8Encoding(false),
            NewLineHandling = NewLineHandling.Entitize };
        using var writer = XmlWriter.Create(path, settings);
        new XmlSerializer(typeof(Text)).Serialize(writer, text);
    }
    public static Text Load(string path)
    {
        using var reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit });
        return (Text)new XmlSerializer(typeof(Text)).Deserialize(reader)!;
    }
}
