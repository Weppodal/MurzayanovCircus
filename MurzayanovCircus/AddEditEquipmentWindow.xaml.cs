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
using System.Windows.Shapes;

namespace MurzayanovCircus
{
    /// <summary>
    /// Логика взаимодействия для AddEditEquipmentWindow.xaml
    /// </summary>
    public partial class AddEditEquipmentWindow : Window
    {
        private Equipment _currentEquipment;

        public AddEditEquipmentWindow(Equipment selectedEquipment)
        {
            InitializeComponent();

            EquipmentTypesComboBox.ItemsSource = CircusEntities.getContext().EquipmentType.OrderBy(at => at.ID).ToList();

            if (selectedEquipment != null)
            {
                _currentEquipment = selectedEquipment;
                EquipmentTypesComboBox.SelectedItem = selectedEquipment.EquipmentType;
                if (selectedEquipment.IsActive) ActiveStatusRadioButton.IsChecked = true;
                else InActiveStatusRadioButton.IsChecked = true;
            }
            else
                _currentEquipment = new Equipment();

            this.DataContext = _currentEquipment;

            if (_currentEquipment.InActivitiesCount > 0)
            {
                EquipmentNameTextBox.IsEnabled = false;
                EquipmentTypesComboBox.IsEnabled = false;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            bool NeedCreateNewType = false; // Чтобы создать новый вид в БД уже после вывода ошибок, чтобы если были другие ошибки кнопка не создавала новый вид.

            string nameText = EquipmentNameTextBox.Text.Trim();
            EquipmentType selectedType = EquipmentTypesComboBox.SelectedItem as EquipmentType;
            string newEquipmentTypeNameText = EquipmentTypesComboBox.Text.Trim();

            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(nameText))
                errors.AppendLine("Пожалуйста, введите название оборудования.");
            if (CircusEntities.getContext().Equipment.Any(a => a.Name.ToLower() == nameText.ToLower() && a.ID != _currentEquipment.ID))
                errors.AppendLine("В цирке уже есть оборудование с этим названием");
            if (selectedType == null)
            {
                if (string.IsNullOrWhiteSpace(newEquipmentTypeNameText))
                    errors.AppendLine("Пожалуйста, выберите тип оборудования из списка или введите новый.");
                if (CircusEntities.getContext().EquipmentType.Any(at => at.Name == newEquipmentTypeNameText))
                    errors.AppendLine("Название этого типа уже есть в списке, пожалуйста, выберите его.");
                else
                {
                    NeedCreateNewType = true;
                }
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (NeedCreateNewType)
            {
                EquipmentType newEquipmentType = new EquipmentType();
                newEquipmentType.ID = CircusEntities.getContext().EquipmentType.Any() ? CircusEntities.getContext().EquipmentType.Max(at => at.ID) + 1 : 1;
                newEquipmentType.Name = newEquipmentTypeNameText;
                CircusEntities.getContext().EquipmentType.Add(newEquipmentType);
                CircusEntities.getContext().SaveChanges();
                selectedType = newEquipmentType;
            }

            try
            {
                _currentEquipment.Name = nameText;
                _currentEquipment.EquipmentType = selectedType;
                _currentEquipment.IsActive = ActiveStatusRadioButton.IsChecked == true; ;

                if (_currentEquipment.ID == 0)
                {
                    _currentEquipment.ID = CircusEntities.getContext().Equipment.Any() ? CircusEntities.getContext().Equipment.Max(s => s.ID) + 1 : 1;
                    CircusEntities.getContext().Equipment.Add(_currentEquipment);
                }
                _currentEquipment.IsActive = ActiveStatusRadioButton.IsChecked == true;

                CircusEntities.getContext().SaveChanges();

                MessageBox.Show("Информация успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.InnerException?.Message ?? ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
