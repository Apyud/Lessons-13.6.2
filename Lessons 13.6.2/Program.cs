
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Collections;

class Program
{


    static void Main(string[] args)
    {
        string text = File.ReadAllText("C:\\input.txt");



        var topWords = AnalyzeText(text, 10);

        DisplayResults(topWords, Path.GetFileName(text));


        static Dictionary<string, int> AnalyzeText(string text, int topCount)
        {

            string cleanedText = Regex.Replace(text.ToLower(), @"[^a-zа-яё\s]", " ");


            var words = cleanedText.Split(new[] { ' ', '\t', '\n', '\r', '.', ',', '!', '?', ';', ':', '-', '(', ')', '[', ']', '{', '}', '"', '\'' },
                                         StringSplitOptions.RemoveEmptyEntries);


            var validWords = words.Where(word => word.Length > 2);


            var wordFrequency = validWords
                .GroupBy(word => word)
                .ToDictionary(group => group.Key, group => group.Count());

            return wordFrequency
                .OrderByDescending(pair => pair.Value)
                .Take(topCount)
                .ToDictionary(pair => pair.Key, pair => pair.Value);
        }



        static void DisplayResults(Dictionary<string, int> topWords, string fileName)
        {
            Console.WriteLine($"\nРезультаты анализа файла: {fileName}");
            Console.WriteLine("┌──────┬────────────────┬────────────┐");
            Console.WriteLine("│ Ранг │ Слово          │ Количество │");
            Console.WriteLine("├──────┼────────────────┼────────────┤");

            int rank = 1;
            foreach (var word in topWords)
            {
                Console.WriteLine($"│ {rank,4} │ {word.Key,-14} │ {word.Value,10} │");
                rank++;
            }
            Console.WriteLine("└──────┴────────────────┴────────────┘");

            // Дополнительная статистика
            Console.WriteLine($"\nОбщее количество уникальных слов: {topWords.Count}");
            if (topWords.Any())
            {
                Console.WriteLine($"Самое частое слово: '{topWords.First().Key}' " +
                                $"(встречается {topWords.First().Value} раз)");
            }


        }
    }
}



