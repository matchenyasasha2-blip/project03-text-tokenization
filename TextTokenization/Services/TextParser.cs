using System.Text.RegularExpressions;
using TextTokenization.Model;
namespace TextTokenization.Services;

public sealed class TextParser
{
    private static readonly Regex Parts = new(
        @"\s+|[\p{L}\p{M}\p{N}]+(?:[-'’][\p{L}\p{M}\p{N}]+)*|[^\s]",
        RegexOptions.Compiled);
    private static bool IsEnd(string value) => value is "." or "!" or "?" or "…";
    private static bool IsClosing(string value) => value is "\"" or "'" or "’" or "”" or "»" or ")" or "]" or "}";

    public Text Parse(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var text = new Text();
        var sentence = new Sentence();
        string whitespace = "";
        bool ended = false;
        foreach (Match match in Parts.Matches(source))
        {
            string value = match.Value;
            if (char.IsWhiteSpace(value[0]))
            {
                whitespace = value;
                continue;
            }

            bool isEnd = IsEnd(value);
            // Группы ?!, ..., а также закрывающие кавычки остаются в предложении.
            if (ended && !isEnd && !IsClosing(value))
            {
                text.Sentences.Add(sentence);
                sentence = new Sentence();
                ended = false;
            }

            sentence.Tokens.Add(char.IsLetterOrDigit(value[0])
                ? new Word(value, whitespace)
                : new Punctuation(value, whitespace));
            whitespace = "";
            ended |= isEnd;
        }
        if (sentence.Tokens.Count > 0) text.Sentences.Add(sentence);
        text.TrailingWhitespace = whitespace;
        return text;
    }
    public Text ParseFile(string path) => Parse(File.ReadAllText(path, System.Text.Encoding.UTF8));
}
