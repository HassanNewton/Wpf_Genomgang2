using System.Windows;
using System.Windows.Controls;

namespace WpfExempel.Pages
{
    /// <summary>
    /// Interaction logic for ContactPage.xaml
    /// </summary>
    public partial class ContactPage : Page
    {
        public ContactPage()
        {
            InitializeComponent();

        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            //MessageBox.Show($"Tack {NameBox.Text}! Vi återkommer så snart vi kan.");
        }
    }
}
