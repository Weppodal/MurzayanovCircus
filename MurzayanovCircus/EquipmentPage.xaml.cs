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
    /// Логика взаимодействия для EquipmentPage.xaml
    /// </summary>
    public partial class EquipmentPage : Page
    {
        private void updateEquipment()
        {
            var currentEquipment = CircusEntities.getContext().Equipment.ToList();

            // Search

            string searchText = SearchTextBox.Text.ToLower().Replace(" ", "").Replace("-", "");

            currentEquipment = currentEquipment.Where(a => a.Name.ToLower().Replace(" ", "").Replace("-", "").Contains(searchText)).ToList();

            // Filter

            if (FilterTypeComboBox.SelectedItem is EquipmentType selectedType && selectedType.ID > 0)
                currentEquipment = currentEquipment.Where(a => a.EquipmentTypeID == selectedType.ID).ToList();

            if (FilterStatusComboBox.SelectedIndex == 1)
                currentEquipment = currentEquipment.Where(e => e.IsActive).ToList();
            if (FilterStatusComboBox.SelectedIndex == 2)
                currentEquipment = currentEquipment.Where(e => !e.IsActive).ToList();

            // Sort

            if (SortComboBox.SelectedIndex == 1)
                currentEquipment = currentEquipment.OrderBy(a => a.Name).ToList();
            if (SortComboBox.SelectedIndex == 2)
                currentEquipment = currentEquipment.OrderByDescending(a => a.Name).ToList();

            // Set
            EquipmentListView.ItemsSource = currentEquipment;
            RecordsCountTextBlock.Text = "Выведено записей: " + currentEquipment.Count.ToString();
        }

        private void updateTypes()
        {
            var types = CircusEntities.getContext().EquipmentType.OrderBy(et => et.ID).ToList();
            types.Insert(0, new EquipmentType { ID = 0, Name = "Все" });
            FilterTypeComboBox.ItemsSource = types;
            FilterTypeComboBox.SelectedIndex = 0;
        }

        public EquipmentPage()
        {
            InitializeComponent();

            updateTypes();
            FilterStatusComboBox.SelectedIndex = 1;
            SortComboBox.SelectedIndex = 0;
        }

        private void DeleteEquipment_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentListView.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Equipment selectedEquipment = EquipmentListView.SelectedItem as Equipment;
            if (selectedEquipment.Activities.Count > 0)
            {
                MessageBox.Show("Нельзя удалить оборудование, которое использовалось хотя бы в 1-м событии.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                    CircusEntities.getContext().Equipment.Remove(selectedEquipment);
                    CircusEntities.getContext().SaveChanges();

                    updateEquipment();

                    MessageBox.Show("Запись успешно удалена!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($" Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            updateEquipment();
        }

        private void FilterTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            updateEquipment();
        }

        private void AddEquipment_Click(object sender, RoutedEventArgs e)
        {
            AddEditEquipmentWindow window = new AddEditEquipmentWindow(null);
            window.ShowDialog();

            if (window.DialogResult == true)
            {
                updateEquipment();
                updateTypes();
            }
        }

        private void EditEquipment_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentListView.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для изменения.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddEditEquipmentWindow window = new AddEditEquipmentWindow(EquipmentListView.SelectedItem as Equipment);
            window.ShowDialog();

            if (window.DialogResult == true)
            {
                updateEquipment();
                updateTypes();
            }
        }
    }
}
