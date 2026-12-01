using System.Xml.Serialization;

namespace TextTokenization.Model;

[XmlRoot("Text")]
public sealed class Text
{
    [XmlArray("Sentences")]
    [XmlArrayItem("Sentence")]
    public List<Sentence> Sentences { get; set; } = new();

    public string TrailingWhitespace { get; set; } = "";

    public override string ToString() =>
        string.Concat(Sentences.Select(sentence => sentence.Render())) + TrailingWhitespace;
}
