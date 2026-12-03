using System.Xml.Serialization;

namespace TextTokenization.Model;

[XmlRoot("Text")]
public sealed class Text
{
    [XmlArray("Sentences")]
    [XmlArrayItem("Sentence")]
    public List<Sentence> Sentences { get; set; } = new();

    public string TrailingWhitespace { get; set; } = "";

    public IEnumerable<(string Word, int Count, SortedSet<int> Lines)> BuildConcordance()
    {
        var entries = new Dictionary<string, (int Count, SortedSet<int> Lines)>();
        int lineNumber = 1;

        foreach (var token in Sentences.SelectMany(sentence => sentence.Tokens))
        {
            // Переносы между токенами хранятся в Prefix. CRLF — один перенос.
            lineNumber += token.Prefix.Replace("\r\n", "\n").Count(character => character is '\r' or '\n');
            if (token is not Word word)
                continue;

            string key = word.Value.ToLowerInvariant();
            if (!entries.TryGetValue(key, out var entry))
                entry = (0, new SortedSet<int>());

            entry.Count++;
            entry.Lines.Add(lineNumber);
            entries[key] = entry;
        }

        return entries.OrderBy(entry => entry.Key, StringComparer.InvariantCulture)
            .Select(entry => (entry.Key, entry.Value.Count, entry.Value.Lines));
    }

    public override string ToString() =>
        string.Concat(Sentences.Select(sentence => sentence.Render())) + TrailingWhitespace;
}
