using System.Text;
using TextTokenization.Model;

namespace TextTokenization.Services;

public static class TextOperations
{
    private const string Consonants = "bcdfghjklmnpqrstvwxyzбвгджзйклмнпрстфхцчшщ";

    public static IEnumerable<Sentence> ByWordCount(Text text) =>
        text.Sentences.OrderBy(sentence => sentence.WordCount);

    public static IEnumerable<Sentence> ByLength(Text text) =>
        text.Sentences.OrderBy(sentence => sentence.Length);

    public static IEnumerable<string> QuestionWords(Text text, int length)
    {
        CheckLength(length);

        return text.Sentences
            .Where(sentence => sentence.IsQuestion)
            .SelectMany(sentence => sentence.Words)
            .Where(word => word.Length == length)
            .Select(word => word.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase);
    }

    public static Text RemoveConsonantWords(Text text, int length)
    {
        CheckLength(length);

        return RemoveWords(text, word => word.Length == length &&
            Consonants.Contains(char.ToLowerInvariant(word.Value[0])));
    }

    public static Text ReplaceWords(Text text, int sentenceIndex, int length, string replacement)
    {
        CheckLength(length);
        ArgumentNullException.ThrowIfNull(replacement);
        if (sentenceIndex < 0 || sentenceIndex >= text.Sentences.Count)
            throw new ArgumentOutOfRangeException(nameof(sentenceIndex), "Нет предложения с таким номером.");

        var rebuiltText = new StringBuilder();
        for (int i = 0; i < text.Sentences.Count; i++)
        {
            var sentence = text.Sentences[i];
            if (i != sentenceIndex)
            {
                rebuiltText.Append(sentence.Render());
                continue;
            }

            foreach (var token in sentence.Tokens)
            {
                string value = token is Word word && word.Length == length ? replacement : token.Value;
                rebuiltText.Append(token.Prefix).Append(value);
            }
        }

        rebuiltText.Append(text.TrailingWhitespace);
        // Подстрока может содержать пробелы и пунктуацию: заново строим корректные токены.
        return new TextParser().Parse(rebuiltText.ToString());
    }

    public static HashSet<string> LoadStopWords(params string[] paths)
    {
        var words = paths
            .SelectMany(path => File.ReadLines(path, Encoding.UTF8))
            .Select(line => line.Trim().Trim('\uFEFF'))
            .Where(line => line.Length > 0)
            .Select(NormalizeWord);

        return new HashSet<string>(words, StringComparer.OrdinalIgnoreCase);
    }

    public static Text RemoveStopWords(Text text, IEnumerable<string> words)
    {
        var stopWords = new HashSet<string>(words.Select(NormalizeWord), StringComparer.OrdinalIgnoreCase);
        return RemoveWords(text, word => stopWords.Contains(NormalizeWord(word.Value)));
    }

    private static string NormalizeWord(string value) => value.Replace('’', '\'').Normalize();

    private static Text RemoveWords(Text text, Func<Word, bool> shouldRemove)
    {
        var result = new Text { TrailingWhitespace = text.TrailingWhitespace };
        foreach (var sentence in text.Sentences)
        {
            var copy = new Sentence();
            foreach (var token in sentence.Tokens)
            {
                if (token is Word word && shouldRemove(word))
                    continue;

                // Сохраняем пробелы перед предложением, даже если его первое слово удалено.
                string prefix = copy.Tokens.Count == 0
                    ? sentence.Tokens[0].Prefix
                    : token.Prefix;
                copy.Tokens.Add(token is Word
                    ? new Word(token.Value, prefix)
                    : new Punctuation(token.Value, prefix));
            }

            if (copy.Tokens.Count > 0)
                result.Sentences.Add(copy);
        }

        return result;
    }

    private static void CheckLength(int length)
    {
        if (length < 1)
            throw new ArgumentOutOfRangeException(nameof(length), "Длина должна быть положительной.");
    }
}
