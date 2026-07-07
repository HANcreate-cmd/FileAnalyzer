using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace FileAnalyzer.Services
{
    public class ContentAnalyzer
    {
        public void Analyze(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                Console.WriteLine("File is empty or could not be read.");
                return;
            }

            // 1. Noktalama İşaretlerini Sayma
            // 1. Noktalama İşaretlerini Analiz Etme
            var punctuationMarks = text.Where(char.IsPunctuation)
                .GroupBy(c => c)
                .Select(g => new { Char = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            int totalPunctuation = punctuationMarks.Sum(x => x.Count);

            // Sonuçları yazdırma
            Console.WriteLine("\n--- ANALYSIS RESULTS ---");
            // İstediğin o özel satırı buraya ekledik:
            Console.WriteLine($"Total {totalPunctuation} punctuation mark."); 
            
            Console.WriteLine("Distribution of punctuation marks:");
            foreach (var item in punctuationMarks)
            {
                Console.WriteLine($"- '{item.Char}': used {item.Count} times ");
            }

            // 2. Kelimeleri Ayıklama (Sadece harfleri tutuyoruz, sayılar gidiyor)
            // \b[a-zçğıöşü]+\b deseni sadece Türkçe ve İngilizce harflerden oluşan kelimeleri yakalar.
            var words = Regex.Matches(text.ToLower(), @"\b[a-zçğıöşü]+\b")
                             .Cast<Match>()
                             .Select(m => m.Value)
                             .ToList();

            // 3. Bağlaçları Filtreleme (Sayılar Regex ile zaten elendi)
            var stopWords = new HashSet<string> { "ve", "veya", "ile", "ama", "fakat", "için", "bir", "bu", "şu", "o", "da", "de", "ki", "mı", "mi", "gibi", "kadar" };
            var filteredWords = words.Where(w => !stopWords.Contains(w)).ToList();

            // 4. Toplam Farklı Kelime Sayısı
            int uniqueWordCount = filteredWords.Distinct().Count();

            // 5. Kelime Frekansları (LINQ ile gruplayıp, sayısına göre azalan şekilde sıralıyoruz)
            var wordFrequencies = filteredWords
                .GroupBy(w => w)
                .Select(g => new { Word = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            // 6. Sonuçları Konsola Yazdırma
            Console.WriteLine("\n--- ANALYSIS RESULTS ---");
            Console.WriteLine($"Total Punctuation Marks: {totalPunctuation}");
            Console.WriteLine($"Total Unique Words: {uniqueWordCount}");
            Console.WriteLine("\nTop Repeated Words:");

            // Konsol dolup taşmasın diye en çok tekrar eden ilk 10 kelimeyi gösteriyoruz
            var topWords = wordFrequencies.Take(10); 
            foreach (var item in topWords)
            {
                Console.WriteLine($"- {item.Word}: {item.Count} times");
            }
        }
    }
}