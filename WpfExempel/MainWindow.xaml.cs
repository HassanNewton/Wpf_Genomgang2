using System.Windows;
using System.Windows.Controls;

namespace WpfExempel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // --- TextBox: Namn ---
        private void NameBox_GotFocus(object sender, RoutedEventArgs e)
        {
            NameBox.SelectAll(); // markera texten
        }

        private void NameBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (NameBox.Text.Length < 2)
                MessageBox.Show("Namnet måste ha minst 2 tecken.");
        }

        private void NameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (PreviewName == null) return;
            PreviewName.Text = $"Namn: {NameBox.Text}";
        }

        // --- TextBox: Email ---
        private void EmailBox_GotFocus(object sender, RoutedEventArgs e)
        {
            EmailBox.SelectAll();
        }

        private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!EmailBox.Text.Contains("@"))
                MessageBox.Show("Ogiltig e-postadress!");
        }

        private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            PreviewEmail.Text = $"E-post: {EmailBox.Text}";
        }

        // --- ComboBox: Stad ---
        private void CityBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CityBox.SelectedItem is ComboBoxItem item)
            {
                PreviewCity.Text = $"Stad: {item.Content}";
            }
        }

        // --- CheckBox: Villkor ---
        private void TermsBox_Checked(object sender, RoutedEventArgs e)
        {
            SubmitButton.IsEnabled = true;
        }

        private void TermsBox_Unchecked(object sender, RoutedEventArgs e)
        {
            SubmitButton.IsEnabled = false;
        }

        // --- Button: Skicka ---
        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            string summary = $"Registrering klar!\\n" +
                             $"Namn: {NameBox.Text}\\n" +
                             $"E-post: {EmailBox.Text}\\n" +
                             $"Stad: {(CityBox.SelectedItem as ComboBoxItem)?.Content}";

            MessageBox.Show(summary, "Resultat");
        }
    }


}