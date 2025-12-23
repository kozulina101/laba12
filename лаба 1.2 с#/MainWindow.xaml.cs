using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WordTrainer
{
    public partial class MainWindow : Window
    {
        private WordList wordList = new WordList();
        private TrainingSession currentSession;

        public MainWindow()
        {
            InitializeComponent();
            LoadCategories();
            UpdateStats();
        }

        private void LoadCategories()
        {
            try
            {
                CategoryComboBox.Items.Clear();
                CategoryComboBox.Items.Add("Все категории");

                var categories = wordList.GetCategories();
                foreach (var category in categories)
                {
                    CategoryComboBox.Items.Add(category);
                }

                if (CategoryComboBox.Items.Count > 0)
                    CategoryComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private void UpdateStats()
        {
            try
            {
                string selectedCategory = CategoryComboBox.SelectedItem?.ToString();

                if (selectedCategory == "Все категории" || string.IsNullOrEmpty(selectedCategory))
                {
                    int totalWords = wordList.Count;
                    int learnedWords = wordList.GetLearnedWordsCount();
                    double progress = totalWords > 0 ? (double)learnedWords / totalWords * 100 : 0;

                    StatsText.Text = $"Всего слов: {totalWords}\n" +
                                   $"Выучено: {learnedWords}/{totalWords}\n" +
                                   $"Прогресс: {progress:F1}%";
                }
                else
                {
                    int totalInCategory = wordList.GetWordsByCategory(selectedCategory).Count;
                    int learnedInCategory = wordList.GetLearnedWordsCountByCategory(selectedCategory);
                    double progress = totalInCategory > 0 ? (double)learnedInCategory / totalInCategory * 100 : 0;

                    StatsText.Text = $"Категория: {selectedCategory}\n" +
                                   $"Слов: {learnedInCategory}/{totalInCategory}\n" +
                                   $"Прогресс: {progress:F1}%";
                }

                UpdateWordsGrid();
            }
            catch (Exception ex)
            {
                StatsText.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void UpdateWordsGrid()
        {
            try
            {
                string selectedCategory = CategoryComboBox.SelectedItem?.ToString();
                List<AbstractWord> wordsToShow;

                if (selectedCategory == "Все категории" || string.IsNullOrEmpty(selectedCategory))
                {
                    wordsToShow = wordList.GetWords();
                }
                else
                {
                    wordsToShow = wordList.GetWordsByCategory(selectedCategory);
                }

                WordsDataGrid.ItemsSource = wordsToShow;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления списка: {ex.Message}");
            }
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateStats();
        }

        private void AddWordButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new AddWordDialog();
                if (dialog.ShowDialog() == true && dialog.CreatedWord != null)
                {
                    wordList.AddWord(dialog.CreatedWord);
                    LoadCategories();
                    UpdateStats();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления слова: {ex.Message}");
            }
        }

        private void StartTrainingButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (wordList.Count == 0)
                {
                    MessageBox.Show("Добавьте слова для тренировки!");
                    return;
                }

                string category = CategoryComboBox.SelectedItem?.ToString();

                if (category == "Все категории")
                {
                    StartTrainingWithCategory("Все категории");
                }
                else
                {
                    StartTrainingWithCategory(category);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка начала тренировки: {ex.Message}");
            }
        }

        private void StartTrainingWithCategory(string category)
        {
            try
            {
                List<AbstractWord> trainingWords;

                if (category == "Все категории")
                {
                    trainingWords = wordList.GetWords();
                }
                else
                {
                    trainingWords = wordList.GetWordsByCategory(category);
                }

                if (trainingWords.Count == 0)
                {
                    MessageBox.Show("Нет слов в выбранной категории!");
                    return;
                }

                currentSession = new TrainingSession(trainingWords);
                StartNewQuestion();

                WordListGrid.Visibility = Visibility.Collapsed;
                TrainingGrid.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void StartNewQuestion()
        {
            try
            {
                if (currentSession.StartNewQuestion())
                {
                    QuestionText.Text = currentSession.CurrentWord.ForeignWord;

                    OptionsPanel.Children.Clear();

                    foreach (var option in currentSession.CurrentOptions)
                    {
                        var radioButton = new RadioButton
                        {
                            Content = option,
                            Margin = new Thickness(0, 5, 0, 5),
                            Tag = option
                        };
                        radioButton.Checked += (s, e) => CheckAnswer(option);
                        OptionsPanel.Children.Add(radioButton);
                    }
                }
                else
                {
                    EndTraining();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания вопроса: {ex.Message}");
            }
        }

        private void CheckAnswer(string answer)
        {
            try
            {
                bool isCorrect = currentSession.CheckAnswer(answer);

                if (isCorrect)
                {
                    MessageBox.Show("✅ Правильно!", "Результат");
                }
                else
                {
                    MessageBox.Show($"❌ Неправильно!\nПравильный ответ: {currentSession.CurrentWord.Translation}",
                                  "Результат");
                }

                // Обновляем статистику после каждого ответа
                UpdateStats();
                NextQuestionButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки ответа: {ex.Message}");
            }
        }

        private void NextQuestionButton_Click(object sender, RoutedEventArgs e)
        {
            NextQuestionButton.IsEnabled = false;
            StartNewQuestion();
        }

        private void EndTrainingButton_Click(object sender, RoutedEventArgs e)
        {
            EndTraining();
        }

        private void EndTraining()
        {
            try
            {
                if (currentSession != null)
                {
                    // Считаем сколько слов теперь выучено (отгадано минимум 2 раза)
                    int newLearnedWords = 0;
                    if (currentSession.TrainingWords != null)
                    {
                        newLearnedWords = currentSession.TrainingWords.Count(w => w.TimesCorrect >= 2);
                    }

                    string message = $"Тренировка завершена!\n\n" +
                                   $"Результат: {currentSession.CorrectAnswers}/{currentSession.TotalQuestions}\n" +
                                   $"Новых выученных слов: {newLearnedWords}";

                    MessageBox.Show(message, "Результаты тренировки");
                }

                WordListGrid.Visibility = Visibility.Visible;
                TrainingGrid.Visibility = Visibility.Collapsed;
                UpdateStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка завершения тренировки: {ex.Message}");
            }
        }

        private void AddSampleButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                wordList.AddSampleData();
                LoadCategories();
                UpdateStats();
                MessageBox.Show("Добавлены примеры слов (35 слов в 5 категориях)!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления примеров: {ex.Message}");
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                wordList.SaveToFile("words.json");
                MessageBox.Show("Словарь сохранен в words.json!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                wordList.LoadFromFile("words.json");
                LoadCategories();
                UpdateStats();
                MessageBox.Show("Словарь загружен из words.json!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        // Удаляем метод WordsDataGrid_SelectionChanged, так как элементов SelectedWordBorder и SelectedWordInfoText нет в XAML
        // private void WordsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        // {
        //     // Этот метод удаляем, так как элементы отсутствуют в XAML
        // }
    }
}