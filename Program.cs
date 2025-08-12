using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY24
{
    internal class Program
    {
        class Review
        {
            public string OriginalText { get; set; }
            public List<string> Tokens { get; set; }
            public string Sentiment { get; set; }

            public Review(string text)
            {
                OriginalText = text;
                Tokens = Tokenize(text);
            }

            private List<string> Tokenize(string text)
            {
                char[] punctuation = { '.', ',', '!', '?', ';', ':', '"', '\'', '(', ')', '[', ']', '{', '}' };
                string lower = text.ToLower();

                foreach (char p in punctuation)
                {
                    lower = lower.Replace(p.ToString(), "");
                }

                return lower.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            }

            public void Score(List<string> positiveWords, List<string> negativeWords)
            {
                int posCount = Tokens.Count(t => positiveWords.Contains(t));
                int negCount = Tokens.Count(t => negativeWords.Contains(t));

                if (posCount > negCount)
                    Sentiment = "Positive";
                else if (negCount > posCount)
                    Sentiment = "Negative";
                else
                    Sentiment = "Neutral";
            }
        }

        static void Main(string[] args)
        {
            List<string> positiveWords = new List<string> { "good", "great", "excellent", "amazing", "love", "wonderful" };
            List<string> negativeWords = new List<string> { "bad", "poor", "terrible", "hate", "awful", "worst" };

            Console.Write("Enter number of reviews: ");
            int N = int.Parse(Console.ReadLine());

            List<Review> reviews = new List<Review>();

            for (int i = 1; i <= N; i++)
            {
                Console.Write($"Review #{i}: ");
                string text = Console.ReadLine();
                Review review = new Review(text);
                review.Score(positiveWords, negativeWords);
                reviews.Add(review);
            }

            int positiveCount = reviews.Count(r => r.Sentiment == "Positive");
            int negativeCount = reviews.Count(r => r.Sentiment == "Negative");
            int neutralCount = reviews.Count(r => r.Sentiment == "Neutral");

            Console.WriteLine("\n Review Sentiments ");
            foreach (var review in reviews)
            {
                Console.WriteLine($"\"{review.OriginalText}\" → {review.Sentiment}");
            }

            Console.WriteLine("\n Overall Stats ");
            Console.WriteLine($"Positive: {positiveCount}");
            Console.WriteLine($"Negative: {negativeCount}");
            Console.WriteLine($"Neutral:  {neutralCount}");

            double total = reviews.Count;
            Console.WriteLine("\n Ratios ");
            Console.WriteLine($"Positive: {(positiveCount / total):P1}");
            Console.WriteLine($"Negative: {(negativeCount / total):P1}");
            Console.WriteLine($"Neutral:  {(neutralCount / total):P1}");

        }
    }
}


