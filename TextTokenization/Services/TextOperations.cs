using System.Text;
using TextTokenization.Model;
namespace TextTokenization.Services;

public static class TextOperations
{
    private const string Consonants = "bcdfghjklmnpqrstvwxyzбвгджзйклмнпрстфхцчшщ";
    public static IEnumerable<Sentence> ByWordCount(Text text) => text.Sentences.OrderBy(s => s.WordCount);
    public static IEnumerable<Sentence> ByLength(Text text) => text.Sentences.OrderBy(s => s.Length);
    public static IEnumerable<string> QuestionWords(Text text, int length)
    {
        CheckLength(length);
        return text.Sentences.Where(s => s.IsQuestion).SelectMany(s => s.Words)
            .Where(w => w.Length == length).Select(w => w.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase);
    }
    public static Text RemoveConsonantWords(Text text, int length)
    {
        CheckLength(length);
        return Remove(text, w => w.Length == length &&
            Consonants.Contains(char.ToLowerInvariant(w.Value[0])));
    }
    public static Text ReplaceWords(Text text, int sentenceIndex, int length, string replacement)
    {
        CheckLength(length);
        ArgumentNullException.ThrowIfNull(replacement);
        if (sentenceIndex < 0 || sentenceIndex >= text.Sentences.Count)
            throw new ArgumentOutOfRangeException(nameof(sentenceIndex), "Нет предложения с таким номером.");
        var result = new StringBuilder();
        for (int i = 0; i < text.Sentences.Count; i++)
        {
            var sentence = text.Sentences[i];
            if (i != sentenceIndex)
            {
                result.Append(sentence.Render());
                continue;
            }

            foreach (var part in sentence.Tokens)
            {
                var (value, prefix) = Sentence.ReadPart(part);
                result.Append(prefix).Append(part is Word word && word.Length == length ? replacement : value);
            }
        }
        result.Append(text.TrailingWhitespace);
        // Подстрока может содержать пробелы и пунктуацию: заново строим корректные токены.
        return new TextParser().Parse(result.ToString());
    }
    public static HashSet<string> LoadStopWords(params string[] paths) => new(
        paths.SelectMany(p => File.ReadLines(p, Encoding.UTF8))
            .Select(s => s.Trim().Trim('\uFEFF')).Where(s => s.Length > 0)
            .Select(Normalize), StringComparer.OrdinalIgnoreCase);
    public static Text RemoveStopWords(Text text, IEnumerable<string> words)
    {
        var stop = new HashSet<string>(words.Select(Normalize), StringComparer.OrdinalIgnoreCase);
        return Remove(text, w => stop.Contains(Normalize(w.Value)));
    }
    private static string Normalize(string value) => value.Replace('’', '\'').Normalize();
    private static Text Remove(Text text, Func<Word, bool> predicate)
    {
        var result = new Text { TrailingWhitespace = text.TrailingWhitespace };
        foreach (var sentence in text.Sentences)
        {
            var copy = new Sentence();
            foreach (var part in sentence.Tokens)
            {
                if (part is Word word && predicate(word)) continue;
                var (value, prefix) = Sentence.ReadPart(part);
                if (copy.Tokens.Count == 0)
                    prefix = Sentence.ReadPart(sentence.Tokens[0]).Prefix;
                copy.Tokens.Add(part is Word ? new Word(value, prefix) : new Punctuation(value, prefix));
            }
            if (copy.Tokens.Count > 0) result.Sentences.Add(copy);
        }
        return result;
    }

    private static void CheckLength(int length)
    {
        if (length < 1) throw new ArgumentOutOfRangeException(nameof(length), "Длина должна быть положительной.");
    }
}
