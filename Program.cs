using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public class Review
{
    public string OriginalText { get; }
    public string ProcessedText { get; }
    public int PositiveCount { get; private set; }
    public int NegativeCount { get; private set; }
    public double PositiveRatio => TotalWords > 0 ? (double)PositiveCount / TotalWords : 0;
    public double NegativeRatio => TotalWords > 0 ? (double)NegativeCount / TotalWords : 0;
    public double NeutralRatio => TotalWords > 0 ? 1 - PositiveRatio - NegativeRatio : 1;
    public int TotalWords { get; private set; }

    public Review(string text)
    {
        OriginalText = text;
        ProcessedText = ProcessText(text);
    }

    private static string ProcessText(string text)
    {
        var noPunctuation = Regex.Replace(text.ToLower(), @"[^\w\s]", " ");
        return Regex.Replace(noPunctuation, @"\s+", " ").Trim();
    }

    public void Analyze(HashSet<string> positiveWords, HashSet<string> negativeWords)
    {
        var words = ProcessedText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        TotalWords = words.Length;

        PositiveCount = words.Count(word => positiveWords.Contains(word));
        NegativeCount = words.Count(word => negativeWords.Contains(word));
    }
}

public class SentimentAnalyzer
{
    private readonly HashSet<string> _positiveWords;
    private readonly HashSet<string> _negativeWords;

    public SentimentAnalyzer(IEnumerable<string> positiveWords, IEnumerable<string> negativeWords)
    {
        _positiveWords = new HashSet<string>(positiveWords.Select(w => w.ToLower()));
        _negativeWords = new HashSet<string>(negativeWords.Select(w => w.ToLower()));
    }

    public List<Review> AnalyzeReviews(IEnumerable<string> reviews)
    {
        return reviews.Select(text =>
        {
            var review = new Review(text);
            review.Analyze(_positiveWords, _negativeWords);
            return review;
        }).ToList();
    }

    public void PrintResults(List<Review> reviews)
    {
        Console.WriteLine("\nIndividual Review Analysis:");
        Console.WriteLine(new string('-', 80));
        Console.WriteLine($"{"Index",-6} {"Positive",-12} {"Negative",-12} {"Neutral",-12} Text Preview");
        Console.WriteLine(new string('-', 80));

        for (int i = 0; i < reviews.Count; i++)
        {
            var review = reviews[i];
            var preview = review.OriginalText.Length > 40
                ? review.OriginalText.Substring(0, 37) + "..."
                : review.OriginalText;

            Console.WriteLine($"{i + 1,-6} {review.PositiveRatio,-12:P1} {review.NegativeRatio,-12:P1} " +
                              $"{review.NeutralRatio,-12:P1} {preview}");
        }

        var totalPositive = reviews.Sum(r => r.PositiveCount);
        var totalNegative = reviews.Sum(r => r.NegativeCount);
        var totalWords = reviews.Sum(r => r.TotalWords);
        var totalNeutral = totalWords - totalPositive - totalNegative;

        Console.WriteLine("\nAggregate Statistics:");
        Console.WriteLine(new string('-', 80));
        Console.WriteLine($"Total Reviews: {reviews.Count}");
        Console.WriteLine($"Positive Words: {totalPositive} ({((double)totalPositive / totalWords):P1})");
        Console.WriteLine($"Negative Words: {totalNegative} ({((double)totalNegative / totalWords):P1})");
        Console.WriteLine($"Neutral Words: {totalNeutral} ({((double)totalNeutral / totalWords):P1})");
    }
}

namespace Product_Review_Sentiment_Tallier
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter positive keywords (comma-separated):");
            var positiveWords = Console.ReadLine()?
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(w => w.Trim())
                .ToList() ?? new List<string>();

            Console.WriteLine("\nEnter negative keywords (comma-separated):");
            var negativeWords = Console.ReadLine()?
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(w => w.Trim())
                .ToList() ?? new List<string>();

            Console.WriteLine("\nEnter reviews (one per line, empty line to finish):");
            var reviews = new List<string>();
            while (true)
            {
                var line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    break;
                reviews.Add(line);
            }

            var analyzer = new SentimentAnalyzer(positiveWords, negativeWords);
            var analyzedReviews = analyzer.AnalyzeReviews(reviews);
            analyzer.PrintResults(analyzedReviews);
        }
    }
}
