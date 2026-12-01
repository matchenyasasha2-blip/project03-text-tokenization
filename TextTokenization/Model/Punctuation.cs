using System.Xml.Serialization;

namespace TextTokenization.Model;

public sealed class Punctuation
{
    [XmlAttribute] public string Value { get; set; } = "";
    [XmlAttribute] public string Prefix { get; set; } = "";

    public Punctuation() { }

    public Punctuation(string value, string prefix = "")
    {
        Value = value;
        Prefix = prefix;
    }
}
