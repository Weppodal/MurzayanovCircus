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
    /// Логика взаимодействия для AddEditAnimalWindow.xaml
    /// </summary>
    public partial class AddEditAnimalWindow : Window
    {
        private Animals _currentAnimal;

        public AddEditAnimalWindow(Animals selectedAnimal)
        {
            InitializeComponent();

            AnimalSpeciesComboBox.ItemsSource = CircusEntities.getContext().AnimalsType.OrderBy(at => at.ID).ToList();

            if (selectedAnimal != null)
            {
                _currentAnimal = selectedAnimal;
                AnimalSpeciesComboBox.SelectedItem = selectedAnimal.AnimalsType;
                if (selectedAnimal.IsActive) ActiveStatusRadioButton.IsChecked = true;
                else InActiveStatusRadioButton.IsChecked = true;
            }
            else
                _currentAnimal = new Animals();

            this.DataContext = _currentAnimal;

            if (_currentAnimal.InActivitiesCount > 0)
            {
                AnimalNameTextBox.IsEnabled = false;
                AnimalSpeciesComboBox.IsEnabled = false;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            bool NeedCreateNewType = false; // Чтобы создать новый вид в БД уже после вывода ошибок, чтобы если были другие ошибки кнопка не создавала новый вид.

            string nameText = AnimalNameTextBox.Text.Trim();
            AnimalsType selectedType = AnimalSpeciesComboBox.SelectedItem as AnimalsType;
            string newAnimalTypeNameText = AnimalSpeciesComboBox.Text.Trim();

            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(nameText))
                errors.AppendLine("Пожалуйста, введите кличку животного.");
            if (CircusEntities.getContext().Animals.Any(a => a.Name.ToLower() == nameText.ToLower() && a.ID != _currentAnimal.ID))
                errors.AppendLine("В цирке уже есть животное с этой кличкой");
            if (selectedType == null)
            {
                if (string.IsNullOrWhiteSpace(newAnimalTypeNameText))
                    errors.AppendLine("Пожалуйста, выберите вид животного из списка или введите новый.");
                if (CircusEntities.getContext().AnimalsType.Any(at => at.Name == newAnimalTypeNameText))
                    errors.AppendLine("Название этого вида уже есть в списке, пожалуйста, выберите его.");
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
                AnimalsType newAnimalType = new AnimalsType();
                newAnimalType.ID = CircusEntities.getContext().AnimalsType.Any() ? CircusEntities.getContext().AnimalsType.Max(at => at.ID) + 1 : 1;
                newAnimalType.Name = newAnimalTypeNameText;
                CircusEntities.getContext().AnimalsType.Add(newAnimalType);
                CircusEntities.getContext().SaveChanges();
                selectedType = newAnimalType;
            }

            try
            {
                _currentAnimal.Name = nameText;
                _currentAnimal.AnimalsType = selectedType;
                _currentAnimal.IsActive = ActiveStatusRadioButton.IsChecked == true; ;

                if (_currentAnimal.ID == 0)
                {
                    _currentAnimal.ID = CircusEntities.getContext().Animals.Any() ? CircusEntities.getContext().Animals.Max(s => s.ID) + 1 : 1;
                    CircusEntities.getContext().Animals.Add(_currentAnimal);
                }
                _currentAnimal.IsActive = ActiveStatusRadioButton.IsChecked == true;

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
