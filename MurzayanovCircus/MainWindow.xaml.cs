using System.Windows;
using System.Windows.Controls;

namespace MurzayanovCircus
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Manager.UserChanged += UpdateInterfaceByRole;

            Manager.MainFrame = MainFrame;
            MainFrame.Navigate(new AuthPage());
        }

        private void EventsPageButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EventsPage());
        }

        private void ActorsPageButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ActorsPage());
        }

        private void AnimalsPageButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AnimalsPage());
        }

        private void EquipmentPageButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EquipmentPage());
        }

        private void UpdateInterfaceByRole()
        {
            if (Manager.CurrentUser == null)
            {
                MenuPanel.Visibility = Visibility.Collapsed;

                UserFIOTextBlock.Text = "";
                UserRoleTextBlock.Text = "";

                UserInfoStackPanel.Visibility = Visibility.Collapsed;
                UnloginButton.Visibility = Visibility.Collapsed;
                return;
            }

            if (Manager.CurrentUser.RoleID > 1)
                MenuPanel.Visibility = Visibility.Visible;

            UserFIOTextBlock.Text = Manager.CurrentUser.FIO;
            UserRoleTextBlock.Text = Manager.CurrentUser.Roles.Name;

            UserInfoStackPanel.Visibility = Visibility.Visible;
            UnloginButton.Visibility = Visibility.Visible;
        }

        private void UnloginButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.CurrentUser = null;
            Manager.MainFrame.Navigate(new AuthPage());
        }
    }
}
