using System.Xml.Serialization;
namespace TextTokenization.Model;

public sealed class Sentence
{
    [XmlArray("Tokens")]
    [XmlArrayItem("Word", typeof(Word))]
    [XmlArrayItem("Punctuation", typeof(Punctuation))]
    public List<object> Tokens { get; set; } = new();
    [XmlIgnore] public IEnumerable<Word> Words => Tokens.OfType<Word>();
    [XmlIgnore] public int WordCount => Words.Count();
    [XmlIgnore] public int Length => ToString().Length;
    [XmlIgnore] public bool IsQuestion => Tokens.OfType<Punctuation>().Any(t => t.Value == "?");
    public string Render() => string.Concat(Tokens.Select(part =>
    {
        var (value, prefix) = ReadPart(part);
        return prefix + value;
    }));
    public override string ToString() => Render().Trim();

    internal static (string Value, string Prefix) ReadPart(object part) => part switch
    {
        Word word => (word.Value, word.Prefix),
        Punctuation punctuation => (punctuation.Value, punctuation.Prefix),
        _ => throw new ArgumentException("Ожидалось слово или знак препинания.", nameof(part))
    };
}
