using System.Text;
using TextTokenization.Model;
using TextTokenization.Services;

const string defaultXmlPath = "result.xml";
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

try
{
    var parser = new TextParser();
    string sourcePath = args.Length > 0
        ? args[0]
        : Path.Combine(AppContext.BaseDirectory, "Examples", "sample.txt");
    Text text = parser.ParseFile(sourcePath);

    string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
    var stopWords = TextOperations.LoadStopWords(
        Path.Combine(dataDirectory, "stopwords_ru.txt"),
        Path.Combine(dataDirectory, "stopwords_en.txt"));

    if (args.Contains("--demo"))
    {
        string xmlPath = args.Length > 2 ? args[2] : defaultXmlPath;
        RunDemo(text, stopWords, xmlPath);
    }
    else
    {
        RunMenu(text, parser, sourcePath, stopWords);
    }
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine("Ошибка: " + ex.Message);
    Environment.ExitCode = 1;
}

static void RunDemo(Text text, IEnumerable<string> stopWords, string xmlPath)
{
    const int wordLength = 3;

    Show("Исходный текст", text);
    ShowSentences("1. По количеству слов", TextOperations.ByWordCount(text));
    ShowSentences("2. По длине предложения", TextOperations.ByLength(text));
    Show($"3. Слова длины {wordLength} в вопросах", string.Join(", ", TextOperations.QuestionWords(text, wordLength)));
    Show($"4. Удалены слова длины {wordLength} с согласной", TextOperations.RemoveConsonantWords(text, wordLength));
    if (text.Sentences.Count > 0)
    {
        var replaced = TextOperations.ReplaceWords(text, 0, wordLength, "[замена]");
        Show($"5. Замена слов длины {wordLength} в предложении 1", replaced);
    }
    Show("6. Удалены стоп-слова", TextOperations.RemoveStopWords(text, stopWords));

    XmlTextSerializer.Save(text, xmlPath);
    Console.WriteLine($"7. XML сохранён: {xmlPath}");
}

static void RunMenu(Text text, TextParser parser, string sourcePath, IEnumerable<string> stopWords)
{
    const string menu = """
        1 — сортировка по словам; 2 — по длине; 3 — слова в вопросах;
        4 — удалить слова с согласной; 5 — заменить слова; 6 — удалить стоп-слова;
        7 — сохранить XML; 8 — восстановить исходный текст; 9 — конкорданс; 0 — выход
        """;

    while (true)
    {
        Console.WriteLine("\nТекущий текст: " + text);
        Console.WriteLine(menu);
        string? choice = Console.ReadLine();
        if (choice is null or "0")
            return;

        try
        {
            switch (choice)
            {
                case "1":
                    ShowSentences("По количеству слов", TextOperations.ByWordCount(text));
                    break;
                case "2":
                    ShowSentences("По длине", TextOperations.ByLength(text));
                    break;
                case "3":
                    int questionWordLength = ReadPositiveNumber("Длина слова:");
                    var words = TextOperations.QuestionWords(text, questionWordLength);
                    Show("Слова в вопросах", string.Join(", ", words));
                    break;
                case "4":
                    text = TextOperations.RemoveConsonantWords(text, ReadPositiveNumber("Длина слова:"));
                    break;
                case "5":
                    int sentenceIndex = ReadPositiveNumber("Номер предложения (с 1):") - 1;
                    int replacedWordLength = ReadPositiveNumber("Длина слова:");
                    Console.WriteLine("Подстрока для замены (может быть пустой):");
                    string replacement = Console.ReadLine() ?? "";
                    text = TextOperations.ReplaceWords(text, sentenceIndex, replacedWordLength, replacement);
                    break;
                case "6":
                    text = TextOperations.RemoveStopWords(text, stopWords);
                    break;
                case "7":
                    Console.WriteLine("Путь XML:");
                    string xmlPath = Console.ReadLine() ?? defaultXmlPath;
                    XmlTextSerializer.Save(text, xmlPath);
                    Console.WriteLine("Сохранено.");
                    break;
                case "8":
                    text = parser.ParseFile(sourcePath);
                    break;
                case "9":
                    Console.WriteLine("\nКонкорданс:");
                    foreach (var (word, count, lines) in text.BuildConcordance())
                        Console.WriteLine($"{word} — {count}: {string.Join(" ", lines)}");
                    break;
                default:
                    Console.WriteLine("Выберите пункт от 0 до 9.");
                    break;
            }
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}

static int ReadPositiveNumber(string prompt)
{
    Console.WriteLine(prompt);
    if (!int.TryParse(Console.ReadLine(), out int number) || number < 1)
        throw new ArgumentException("Введите положительное целое число.");

    return number;
}

static void Show(string title, object value)
{
    Console.WriteLine($"\n{title}:");
    Console.WriteLine(value);
}

static void ShowSentences(string title, IEnumerable<Sentence> sentences)
{
    Console.WriteLine($"\n{title}:");
    foreach (var sentence in sentences)
        Console.WriteLine($"[{sentence.WordCount} слов; {sentence.Length} символов] {sentence}");
}
