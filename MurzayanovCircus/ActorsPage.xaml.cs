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
using static MurzayanovCircus.EventsPage;

namespace MurzayanovCircus
{
    /// <summary>
    /// Логика взаимодействия для ActorsPage.xaml
    /// </summary>
    public partial class ActorsPage : Page
    {
        private void updateActors()
        {
            var currentActors = CircusEntities.getContext().Staff.Where(a => a.RoleID == 1).ToList();

            // Search

            string searchText = SearchTextBox.Text.ToLower()
                .Replace(" ", "")
                .Replace("+", "")
                .Replace("-", "")
                .Replace("(", "")
                .Replace(")", "");

            currentActors = currentActors.Where(
                a =>
                a.Surname.ToLower().Contains(searchText)
                || a.Name.ToLower().Contains(searchText)
                || (a.Patronymic != null && a.Patronymic.ToLower().Contains(searchText))
                || a.Phone.Replace(" ", "")
                .Replace("+", "")
                .Replace("-", "")
                .Replace("(", "")
                .Replace(")", "").Contains(searchText)
                ).ToList();

            // Filter

            if (FilterComboBox.SelectedIndex == 1)
                currentActors = currentActors.Where(a => a.IsActive).ToList();
            if (FilterComboBox.SelectedIndex == 2)
                currentActors = currentActors.Where(a => !a.IsActive).ToList();

            // Sort

            if (SortComboBox.SelectedIndex == 1)
                currentActors = currentActors.OrderBy(a => a.Surname).ToList();
            else if (SortComboBox.SelectedIndex == 2)
                currentActors = currentActors.OrderByDescending(a => a.Surname).ToList();

            // Set
            ActorsListView.ItemsSource = currentActors;
            RecordsCountTextBlock.Text = "Выведено записей: " + currentActors.Count.ToString();
        }

        public ActorsPage()
        {
            InitializeComponent();

            SortComboBox.SelectedIndex = 0;
            FilterComboBox.SelectedIndex = 1;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            updateActors();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            updateActors();
        }

        private void AddActor_Click(object sender, RoutedEventArgs e)
        {
            AddEditStaffWindow window = new AddEditStaffWindow(null);

            if (window.ShowDialog() == true)
                updateActors();
        }

        private void DeleteActor_Click(object sender, RoutedEventArgs e)
        {
            if (ActorsListView.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Staff selectedActor = ActorsListView.SelectedItem as Staff;
            if (selectedActor.Activities.Count > 0)
            {
                MessageBox.Show("Нельзя удалить артиста, который участвовал хотя бы в 1-м событии.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы точно хотите удалить запись?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    CircusEntities.getContext().Staff.Remove(selectedActor);
                    CircusEntities.getContext().SaveChanges();

                    updateActors();

                    MessageBox.Show("Запись успешно удалена!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($" Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditActor_Click(object sender, RoutedEventArgs e)
        {
            if (ActorsListView.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для изменения.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddEditStaffWindow window = new AddEditStaffWindow(ActorsListView.SelectedItem as Staff);

            if (window.ShowDialog() == true)
                updateActors();
        }

        private void SecurePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            Staff currentActor = (sender as Button).DataContext as Staff;

            currentActor.NeedSecurePassword = !currentActor.NeedSecurePassword;

            updateActors();
        }
    }
}
