using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MurzayanovCircus
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string loginText = LoginTextBox.Text.Trim();
            string passwordText = PasswordTextBox.Text.Trim();

            var user = CircusEntities.getContext().Staff.FirstOrDefault(s => s.Login == loginText && s.Password == passwordText);

            if (user != null)
            {
                Manager.CurrentUser = user;
                Manager.MainFrame.Navigate(new EventsPage());
            }
            else
                WrongTextBlock.Visibility = Visibility.Visible;
        }
    }
}
