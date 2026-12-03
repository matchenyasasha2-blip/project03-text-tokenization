using TextTokenization.Model;
using TextTokenization.Services;

var parser = new TextParser();
int count = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAIL: " + name);
    count++; Console.WriteLine("PASS: " + name);
}
var text = parser.Parse("  Кот спит.\nГде кот и дом?! «Кто там?» Last\tline  ");
Check(text.ToString() == "  Кот спит.\nГде кот и дом?! «Кто там?» Last\tline  ", "Точное сохранение пробелов, табуляции и переносов");
Check(text.Sentences.Count == 4, "Границы предложений, ?!, кавычки и незавершённый текст");
Check(text.Sentences[1].WordCount == 4, "Количество слов");
Check(TextOperations.ByWordCount(text).Select(s => s.WordCount).SequenceEqual(new[] {2,2,2,4}), "Задание 1");
Check(TextOperations.ByLength(text).Select(s => s.Length).SequenceEqual(text.Sentences.Select(s => s.Length).Order()), "Задание 2");
Check(TextOperations.QuestionWords(parser.Parse("Кот кот? КОТ дом. Где кот?"), 3).SequenceEqual(new[] {"Кот", "Где"}), "Задание 3: вопросы и уникальность");
Check(TextOperations.RemoveConsonantWords(parser.Parse("Кот, оса и дом! The cat ate."), 3).ToString() == ", оса и! ate.", "Задание 4: два языка и пунктуация");
var changed = TextOperations.ReplaceWords(parser.Parse("Кот спит. Дом тут?"), 1, 3, "новый дом");
Check(changed.ToString() == "Кот спит. новый дом новый дом?" && changed.Sentences[1].WordCount == 4, "Задание 5: выбранное предложение, замена фразой");
Check(TextOperations.ReplaceWords(parser.Parse("Кот спит."), 0, 3, "").ToString() == " спит.", "Пустая подстрока");
Check(TextOperations.ReplaceWords(parser.Parse("Кот спит."), 0, 3, "Да! Нет?").Sentences.Count == 3, "Повторный разбор пунктуации замены");
var stop = TextOperations.LoadStopWords(Path.Combine(AppContext.BaseDirectory,"Data","stopwords_ru.txt"), Path.Combine(AppContext.BaseDirectory,"Data","stopwords_en.txt"));
Check(TextOperations.RemoveStopWords(parser.Parse("И кот the cat and дом."), stop).ToString() == "кот cat дом.", "Задание 6: реальные словари и регистр");
Check(TextOperations.RemoveStopWords(parser.Parse("A’s cat."), new[] {"a's"}).ToString() == "cat.", "Типографский апостроф");
string xml = Path.GetTempFileName();
try
{
    XmlTextSerializer.Save(text, xml);
    var restored = XmlTextSerializer.Load(xml);
    Check(restored.ToString() == text.ToString() && restored.Sentences[0].Tokens[0] is Word && restored.Sentences[0].Tokens[^1] is Punctuation, "Задание 7: XML round-trip и типы токенов");
}
finally { File.Delete(xml); }
Check(parser.Parse("").Sentences.Count == 0 && parser.Parse(" \t\n").ToString() == " \t\n", "Пустой текст и пробелы");
Check(parser.Parse("Hello-world, don't ёж!").Sentences[0].WordCount == 3, "Дефис, апостроф и ё");
bool rejected = false;
try { TextOperations.RemoveConsonantWords(text, 0); } catch (ArgumentOutOfRangeException) { rejected = true; }
Check(rejected, "Некорректная длина");
rejected = false;
try { TextOperations.ReplaceWords(text, 100, 3, "x"); } catch (ArgumentOutOfRangeException) { rejected = true; }
Check(rejected, "Некорректный номер предложения");
Check(text.ToString().StartsWith("  Кот"), "Операции не изменяют исходный объект");
Check(TextOperations.RemoveConsonantWords(parser.Parse("Кот? Дом?"), 3).ToString() == "? ?", "Разделители предложений после удаления всех слов");

var example = parser.Parse("""
    Peter Piper picked a peck of pickled peppers. A peck of pickled
    peppers Peter Piper picked. If Peter Piper picked a peck of
    pickled peppers, where is the peck that Peter Piper picked?
    """);
var expectedConcordance = new[]
{
    ("a", 3, "1 2"), ("if", 1, "2"), ("is", 1, "3"), ("of", 3, "1 2"),
    ("peck", 4, "1 2 3"), ("peppers", 3, "1 2 3"), ("peter", 4, "1 2 3"),
    ("picked", 4, "1 2 3"), ("pickled", 3, "1 3"), ("piper", 4, "1 2 3"),
    ("that", 1, "3"), ("the", 1, "3"), ("where", 1, "3")
};
var concordance = example.BuildConcordance()
    .Select(entry => (entry.Word, entry.Count, string.Join(" ", entry.Lines)));
Check(concordance.SequenceEqual(expectedConcordance), "Проект 04: конкорданс из примера задания");

var cat = parser.Parse("\r\nКот кот!\r\n\n…\rКОТ").BuildConcordance().Single();
Check(cat.Word == "кот" && cat.Count == 3 && cat.Lines.SequenceEqual(new[] { 2, 5 }),
    "Проект 04: регистр, пустые строки, LF, CRLF и CR");
Check(!parser.Parse("\n?!").BuildConcordance().Any(), "Проект 04: текст без слов");

Console.WriteLine($"Всего успешно: {count}");
