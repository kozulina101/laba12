using System.Collections.Generic;
using System.Linq;

namespace WordTrainer
{
    public class WordList
    {
        private List<AbstractWord> words = new List<AbstractWord>();
        private readonly ISaveList<List<AbstractWord>> _serializer = new JsonWordSaver();

        public void AddWord(AbstractWord word) => words.Add(word);

        public void RemoveWord(int index)
        {
            if (index >= 0 && index < words.Count)
                words.RemoveAt(index);
        }

        public void SaveToFile(string path) => _serializer.Save(words, path);
        public void LoadFromFile(string path) => words = _serializer.Load(path);

        public List<AbstractWord> GetWords() => words;
        public AbstractWord GetWord(int index) => (index >= 0 && index < words.Count) ? words[index] : null;
        public int Count => words.Count;

        public List<string> GetCategories() => words.Select(w => w.Category).Distinct().OrderBy(c => c).ToList();

        public List<AbstractWord> GetWordsByCategory(string category) =>
            words.Where(w => w.Category == category).ToList();

        public Dictionary<string, int> GetCategoryStats()
        {
            return words
                .GroupBy(w => w.Category)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        // Новый метод: статистика по категориям
        public Dictionary<string, (int total, int correct)> GetCategoryTrainingStats()
        {
            var stats = new Dictionary<string, (int total, int correct)>();

            foreach (var word in words)
            {
                if (!stats.ContainsKey(word.Category))
                {
                    stats[word.Category] = (0, 0);
                }

                var current = stats[word.Category];
                stats[word.Category] = (current.total + word.TimesShown, current.correct + word.TimesCorrect);
            }

            return stats;
        }

        // Метод для проверки существования категории
        public bool CategoryExists(string category) =>
            words.Any(w => w.Category == category);

        public void AddSampleData()
        {
            if (words.Count == 0)
            {
                // Животные
                AddWord(new SimpleWord
                {
                    ForeignWord = "Cat",
                    Translation = "Кошка",
                    Category = "Animals",
                    Difficulty = 1,
                    PartOfSpeech = "Noun"
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Dog",
                    Translation = "Собака",
                    Category = "Animals",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Elephant",
                    Translation = "Слон",
                    Category = "Animals",
                    Difficulty = 2
                });

                // Фрукты
                AddWord(new SimpleWord
                {
                    ForeignWord = "Apple",
                    Translation = "Яблоко",
                    Category = "Fruits",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Banana",
                    Translation = "Банан",
                    Category = "Fruits",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Orange",
                    Translation = "Апельсин",
                    Category = "Fruits",
                    Difficulty = 1
                });

                // Глаголы
                AddWord(new VerbWord
                {
                    ForeignWord = "Run",
                    Translation = "Бежать",
                    Category = "Verbs",
                    Difficulty = 2,
                    PastTense = "ran",
                    PastParticiple = "run"
                });
                AddWord(new VerbWord
                {
                    ForeignWord = "Eat",
                    Translation = "Есть",
                    Category = "Verbs",
                    Difficulty = 1,
                    PastTense = "ate",
                    PastParticiple = "eaten"
                });
                AddWord(new VerbWord
                {
                    ForeignWord = "Sleep",
                    Translation = "Спать",
                    Category = "Verbs",
                    Difficulty = 1,
                    PastTense = "slept",
                    PastParticiple = "slept"
                });

                // Фразы
                AddWord(new PhraseWord
                {
                    ForeignWord = "How are you?",
                    Translation = "Как дела?",
                    Category = "Phrases",
                    Difficulty = 1,
                    ExampleUsage = "How are you today?"
                });
                AddWord(new PhraseWord
                {
                    ForeignWord = "Thank you",
                    Translation = "Спасибо",
                    Category = "Phrases",
                    Difficulty = 1,
                    ExampleUsage = "Thank you very much!"
                });
            }
        }
    }
}