using System.Xml.Serialization;

namespace TextTokenization.Model;

public sealed class Sentence
{
    [XmlArray("Tokens")]
    [XmlArrayItem("Word", typeof(Word))]
    [XmlArrayItem("Punctuation", typeof(Punctuation))]
    public List<Token> Tokens { get; set; } = new();

    [XmlIgnore]
    public IEnumerable<Word> Words => Tokens.OfType<Word>();

    [XmlIgnore]
    public int WordCount => Words.Count();

    [XmlIgnore]
    public int Length => ToString().Length;

    [XmlIgnore]
    public bool IsQuestion => Tokens.OfType<Punctuation>().Any(mark => mark.Value == "?");

    public string Render() => string.Concat(Tokens.Select(token => token.Prefix + token.Value));

    public override string ToString() => Render().Trim();
}
