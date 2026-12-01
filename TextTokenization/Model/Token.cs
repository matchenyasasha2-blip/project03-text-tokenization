using System.Xml.Serialization;

namespace TextTokenization.Model;

[XmlInclude(typeof(Word))]
[XmlInclude(typeof(Punctuation))]
public abstract class Token
{
    [XmlAttribute]
    public string Value { get; set; } = "";

    [XmlAttribute]
    public string Prefix { get; set; } = "";

    protected Token() { }

    protected Token(string value, string prefix)
    {
        Value = value;
        Prefix = prefix;
    }
}

public sealed class Word : Token
{
    public Word() { }
    public Word(string value, string prefix = "") : base(value, prefix) { }

    // Длина слова — количество букв и цифр, без внутренних дефисов и апострофов.
    [XmlIgnore]
    public int Length => Value.Count(char.IsLetterOrDigit);
}

public sealed class Punctuation : Token
{
    public Punctuation() { }
    public Punctuation(string value, string prefix = "") : base(value, prefix) { }
}
