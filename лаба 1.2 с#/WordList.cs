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

        public List<AbstractWord> GetWords() => words.ToList();

        public AbstractWord GetWord(int index) => (index >= 0 && index < words.Count) ? words[index] : null;

        public int Count => words.Count;

        public List<string> GetCategories() => words.Select(w => w.Category).Distinct().OrderBy(c => c).ToList();

        public List<AbstractWord> GetWordsByCategory(string category) =>
            words.Where(w => w.Category == category).ToList();

        // Новая статистика: выученные слова (правильно отгаданы минимум 2 раза)
        public int GetLearnedWordsCount()
        {
            return words.Count(w => w.TimesCorrect >= 2);
        }

        public int GetLearnedWordsCountByCategory(string category)
        {
            return words
                .Where(w => w.Category == category && w.TimesCorrect >= 2)
                .Count();
        }

        public Dictionary<string, (int total, int learned)> GetCategoryStats()
        {
            var stats = new Dictionary<string, (int total, int learned)>();

            var categories = words.Select(w => w.Category).Distinct();

            foreach (var category in categories)
            {
                int total = words.Count(w => w.Category == category);
                int learned = words.Count(w => w.Category == category && w.TimesCorrect >= 2);
                stats[category] = (total, learned);
            }

            return stats;
        }

        public void AddSampleData()
        {
            if (words.Count == 0)
            {
                // Животные (7 слов)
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
                AddWord(new SimpleWord
                {
                    ForeignWord = "Lion",
                    Translation = "Лев",
                    Category = "Animals",
                    Difficulty = 2
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Tiger",
                    Translation = "Тигр",
                    Category = "Animals",
                    Difficulty = 2
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Bird",
                    Translation = "Птица",
                    Category = "Animals",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Fish",
                    Translation = "Рыба",
                    Category = "Animals",
                    Difficulty = 1
                });

                // Фрукты (6 слов)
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
                AddWord(new SimpleWord
                {
                    ForeignWord = "Strawberry",
                    Translation = "Клубника",
                    Category = "Fruits",
                    Difficulty = 2
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Grape",
                    Translation = "Виноград",
                    Category = "Fruits",
                    Difficulty = 2
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Watermelon",
                    Translation = "Арбуз",
                    Category = "Fruits",
                    Difficulty = 2
                });

                // Глаголы (7 слов)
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
                AddWord(new VerbWord
                {
                    ForeignWord = "Read",
                    Translation = "Читать",
                    Category = "Verbs",
                    Difficulty = 1,
                    PastTense = "read",
                    PastParticiple = "read"
                });
                AddWord(new VerbWord
                {
                    ForeignWord = "Write",
                    Translation = "Писать",
                    Category = "Verbs",
                    Difficulty = 2,
                    PastTense = "wrote",
                    PastParticiple = "written"
                });
                AddWord(new VerbWord
                {
                    ForeignWord = "Speak",
                    Translation = "Говорить",
                    Category = "Verbs",
                    Difficulty = 2,
                    PastTense = "spoke",
                    PastParticiple = "spoken"
                });
                AddWord(new VerbWord
                {
                    ForeignWord = "Learn",
                    Translation = "Учить",
                    Category = "Verbs",
                    Difficulty = 2,
                    PastTense = "learned",
                    PastParticiple = "learned"
                });

                // Цвета (5 слов)
                AddWord(new SimpleWord
                {
                    ForeignWord = "Red",
                    Translation = "Красный",
                    Category = "Colors",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Blue",
                    Translation = "Синий",
                    Category = "Colors",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Green",
                    Translation = "Зеленый",
                    Category = "Colors",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Yellow",
                    Translation = "Желтый",
                    Category = "Colors",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Black",
                    Translation = "Черный",
                    Category = "Colors",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "White",
                    Translation = "Белый",
                    Category = "Colors",
                    Difficulty = 1
                });
                AddWord(new SimpleWord
                {
                    ForeignWord = "Purple",
                    Translation = "Фиолетовый",
                    Category = "Colors",
                    Difficulty = 2
                });

                // Фразы (5 слов)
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
                AddWord(new PhraseWord
                {
                    ForeignWord = "Good morning",
                    Translation = "Доброе утро",
                    Category = "Phrases",
                    Difficulty = 1,
                    ExampleUsage = "Good morning, everyone!"
                });
                AddWord(new PhraseWord
                {
                    ForeignWord = "I love you",
                    Translation = "Я люблю тебя",
                    Category = "Phrases",
                    Difficulty = 2,
                    ExampleUsage = "I love you so much!"
                });
                AddWord(new PhraseWord
                {
                    ForeignWord = "What's your name?",
                    Translation = "Как тебя зовут?",
                    Category = "Phrases",
                    Difficulty = 2,
                    ExampleUsage = "What's your name, please?"
                });
                AddWord(new PhraseWord
                {
                    ForeignWord = "Where are you from?",
                    Translation = "Откуда ты?",
                    Category = "Phrases",
                    Difficulty = 2,
                    ExampleUsage = "Where are you from originally?"
                });
                AddWord(new PhraseWord
                {
                    ForeignWord = "Nice to meet you",
                    Translation = "Приятно познакомиться",
                    Category = "Phrases",
                    Difficulty = 2,
                    ExampleUsage = "Nice to meet you too!"
                });
            }
        }
    }
}