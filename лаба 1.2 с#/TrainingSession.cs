using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer
{
    public class TrainingSession
    {
        private List<AbstractWord> currentWords;
        private AbstractWord currentWord;
        private List<string> currentOptions;
        private Random random = new Random();

        public int CorrectAnswers { get; private set; }
        public int TotalQuestions { get; private set; }
        public double SuccessPercentage => TotalQuestions > 0 ? (double)CorrectAnswers / TotalQuestions * 100 : 0;

        public AbstractWord CurrentWord => currentWord;
        public List<string> CurrentOptions => currentOptions;

        // Новое свойство для доступа к словам тренировки
        public List<AbstractWord> TrainingWords => currentWords.ToList();

        public TrainingSession(List<AbstractWord> words)
        {
            currentWords = new List<AbstractWord>(words);
            CorrectAnswers = 0;
            TotalQuestions = 0;
        }

        public bool StartNewQuestion()
        {
            if (currentWords.Count == 0) return false;

            currentWord = currentWords[random.Next(currentWords.Count)];
            GenerateOptions();
            return true;
        }

        private void GenerateOptions()
        {
            currentOptions = new List<string> { currentWord.Translation };

            var otherWords = currentWords.Where(w => w != currentWord).ToList();

            if (otherWords.Count >= 3)
            {
                var wrongOptions = otherWords
                    .Select(w => w.Translation)
                    .Distinct()
                    .OrderBy(x => random.Next())
                    .Take(3)
                    .ToList();

                currentOptions.AddRange(wrongOptions);
            }
            else
            {
                while (currentOptions.Count < 4)
                {
                    currentOptions.Add($"Вариант {currentOptions.Count}");
                }
            }

            currentOptions = currentOptions.OrderBy(x => random.Next()).ToList();
        }

        public bool CheckAnswer(string selectedOption)
        {
            TotalQuestions++;
            bool isCorrect = selectedOption == currentWord.Translation;

            if (isCorrect)
            {
                CorrectAnswers++;
                currentWord.RecordAnswer(true);
            }
            else
            {
                currentWord.RecordAnswer(false);
            }

            return isCorrect;
        }
    }
}