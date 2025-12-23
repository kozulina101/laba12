using System.Windows;

namespace WordTrainer
{
    public partial class AddWordDialog : Window
    {
        public AbstractWord CreatedWord { get; private set; }

        public AddWordDialog()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ForeignWordBox.Text) ||
                string.IsNullOrWhiteSpace(TranslationBox.Text) ||
                string.IsNullOrWhiteSpace(CategoryBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            CreatedWord = new SimpleWord
            {
                ForeignWord = ForeignWordBox.Text.Trim(),
                Translation = TranslationBox.Text.Trim(),
                Category = CategoryBox.Text.Trim(),
                Difficulty = 1
            };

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