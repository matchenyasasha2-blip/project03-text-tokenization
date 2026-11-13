using System.Text;
using TextTokenization.Model;
using TextTokenization.Services;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
try
{
    var parser = new TextParser();
    string examples = Path.Combine(AppContext.BaseDirectory, "Examples", "sample.txt");
    Text text = parser.ParseFile(args.Length > 0 ? args[0] : examples);
    string data = Path.Combine(AppContext.BaseDirectory, "Data");
    var stop = TextOperations.LoadStopWords(Path.Combine(data, "stopwords_ru.txt"), Path.Combine(data, "stopwords_en.txt"));
    if (args.Contains("--demo"))
    {
        Show("Исходный текст", text);
        Show("1. По количеству слов", TextOperations.ByWordCount(text));
        Show("2. По длине предложения", TextOperations.ByLength(text));
        Show("3. Слова длины 3 в вопросах", string.Join(", ", TextOperations.QuestionWords(text, 3)));
        Show("4. Удалены слова длины 3 с согласной", TextOperations.RemoveConsonantWords(text, 3));
        if (text.Sentences.Count > 0) Show("5. Замена слов длины 3 в предложении 1", TextOperations.ReplaceWords(text, 0, 3, "[замена]"));
        Show("6. Удалены стоп-слова", TextOperations.RemoveStopWords(text, stop));
        string xml = args.Length > 2 ? args[2] : "result.xml";
        XmlTextSerializer.Save(text, xml);
        Console.WriteLine($"7. XML сохранён: {xml}");
        return;
    }
    while (true)
    {
        Console.WriteLine("\nТекущий текст: " + text);
        Console.WriteLine("1 — сортировка по словам; 2 — по длине; 3 — слова в вопросах;\n4 — удалить слова с согласной; 5 — заменить слова; 6 — удалить стоп-слова;\n7 — сохранить XML; 8 — восстановить исходный текст; 0 — выход");
        string? choice = Console.ReadLine();
        if (choice is null or "0") break;
        try
        {
            switch (choice)
            {
                case "1": Show("По количеству слов", TextOperations.ByWordCount(text)); break;
                case "2": Show("По длине", TextOperations.ByLength(text)); break;
                case "3": Show("Слова в вопросах", string.Join(", ", TextOperations.QuestionWords(text, Number("Длина слова:")))); break;
                case "4": text = TextOperations.RemoveConsonantWords(text, Number("Длина слова:")); break;
                case "5":
                    int index = Number("Номер предложения (с 1):") - 1;
                    int length = Number("Длина слова:");
                    Console.WriteLine("Подстрока для замены (может быть пустой):");
                    text = TextOperations.ReplaceWords(text, index, length, Console.ReadLine() ?? ""); break;
                case "6": text = TextOperations.RemoveStopWords(text, stop); break;
                case "7": Console.WriteLine("Путь XML:"); XmlTextSerializer.Save(text, Console.ReadLine() ?? "result.xml"); Console.WriteLine("Сохранено."); break;
                case "8": text = parser.ParseFile(args.Length > 0 ? args[0] : examples); break;
                default: Console.WriteLine("Выберите пункт от 0 до 8."); break;
            }
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        { Console.WriteLine("Ошибка: " + ex.Message); }
    }
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
{ Console.Error.WriteLine("Ошибка: " + ex.Message); Environment.ExitCode = 1; }

static int Number(string prompt)
{
    Console.WriteLine(prompt);
    if (!int.TryParse(Console.ReadLine(), out int number) || number < 1)
        throw new ArgumentException("Введите положительное целое число.");
    return number;
}
static void Show(string title, object value)
{
    Console.WriteLine("\n" + title + ":");
    if (value is IEnumerable<Sentence> sentences)
        foreach (var s in sentences) Console.WriteLine($"[{s.WordCount} слов; {s.Length} символов] {s}");
    else Console.WriteLine(value);
}
