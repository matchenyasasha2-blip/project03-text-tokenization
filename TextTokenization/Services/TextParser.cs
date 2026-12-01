using System.Text;
using System.Text.RegularExpressions;
using TextTokenization.Model;

namespace TextTokenization.Services;

public sealed class TextParser
{
    private static readonly Regex TextParts = new(
        @"\s+|[\p{L}\p{M}\p{N}]+(?:[-'’][\p{L}\p{M}\p{N}]+)*|[^\s]",
        RegexOptions.Compiled);

    public Text ParseFile(string path) => Parse(File.ReadAllText(path, Encoding.UTF8));

    public Text Parse(string source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var text = new Text();
        var sentence = new Sentence();
        string pendingWhitespace = "";
        bool sentenceEnded = false;

        foreach (Match match in TextParts.Matches(source))
        {
            string value = match.Value;
            if (char.IsWhiteSpace(value[0]))
            {
                pendingWhitespace = value;
                continue;
            }

            bool isSentenceEnd = IsSentenceEnd(value);
            // Группы ?!, ..., а также закрывающие кавычки остаются в предложении.
            if (sentenceEnded && !isSentenceEnd && !IsClosingPunctuation(value))
            {
                text.Sentences.Add(sentence);
                sentence = new Sentence();
                sentenceEnded = false;
            }

            Token token = char.IsLetterOrDigit(value[0])
                ? new Word(value, pendingWhitespace)
                : new Punctuation(value, pendingWhitespace);
            sentence.Tokens.Add(token);

            pendingWhitespace = "";
            sentenceEnded = sentenceEnded || isSentenceEnd;
        }

        if (sentence.Tokens.Count > 0)
            text.Sentences.Add(sentence);

        text.TrailingWhitespace = pendingWhitespace;
        return text;
    }

    private static bool IsSentenceEnd(string value) => value is "." or "!" or "?" or "…";

    private static bool IsClosingPunctuation(string value) =>
        value is "\"" or "'" or "’" or "”" or "»" or ")" or "]" or "}";
}
