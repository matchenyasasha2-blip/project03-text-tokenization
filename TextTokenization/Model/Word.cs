using System.Xml.Serialization;

namespace TextTokenization.Model;

public sealed class Word
{
    [XmlAttribute] public string Value { get; set; } = "";
    [XmlAttribute] public string Prefix { get; set; } = "";

    public Word() { }

    public Word(string value, string prefix = "")
    {
        Value = value;
        Prefix = prefix;
    }

    // Длина слова — количество букв и цифр, без внутренних дефисов и апострофов.
    [XmlIgnore] public int Length => Value.Count(char.IsLetterOrDigit);
}
