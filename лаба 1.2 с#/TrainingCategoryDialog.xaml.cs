using System.Collections.Generic;
using System.Windows;

namespace WordTrainer
{
    public partial class TrainingCategoryDialog : Window
    {
        public string SelectedCategory { get; private set; }

        public TrainingCategoryDialog(List<string> categories)
        {
            InitializeComponent();

            foreach (var category in categories)
            {
                CategoryComboBox.Items.Add(category);
            }

            if (CategoryComboBox.Items.Count > 0)
            {
                CategoryComboBox.SelectedIndex = 0;
            }

            CategoryComboBox.IsEnabled = false;
            SpecificCategoryRadio.Checked += (s, e) => CategoryComboBox.IsEnabled = true;
            AllCategoriesRadio.Checked += (s, e) => CategoryComboBox.IsEnabled = false;
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (AllCategoriesRadio.IsChecked == true)
            {
                SelectedCategory = "Все категории";
            }
            else
            {
                if (CategoryComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите категорию!");
                    return;
                }
                SelectedCategory = CategoryComboBox.SelectedItem.ToString();
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}