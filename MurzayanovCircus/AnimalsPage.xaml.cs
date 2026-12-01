using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
    /// Логика взаимодействия для AnimalsPage.xaml
    /// </summary>
    public partial class AnimalsPage : Page
    {
        private void updateAnimals()
        {
            var currentAnimals = CircusEntities.getContext().Animals.ToList();

            // Search

            string searchText = SearchTextBox.Text.ToLower().Replace(" ", "").Replace("-", "");

            currentAnimals = currentAnimals.Where(a => a.Name.ToLower().Replace(" ", "").Replace("-", "").Contains(searchText)).ToList();

            // Filter

            if (FilterSpeciesComboBox.SelectedItem is AnimalsType selectedType && selectedType.ID > 0)
                currentAnimals = currentAnimals.Where(a => a.AnimalTypeID == FilterSpeciesComboBox.SelectedIndex).ToList();

            if (FilterStatusComboBox.SelectedIndex == 1)
                currentAnimals = currentAnimals.Where(e => e.IsActive).ToList();
            if (FilterStatusComboBox.SelectedIndex == 2)
                currentAnimals = currentAnimals.Where(e => !e.IsActive).ToList();

            // Sort

            if (SortComboBox.SelectedIndex == 1)
                currentAnimals = currentAnimals.OrderBy(a => a.Name).ToList();
            if (SortComboBox.SelectedIndex == 2)
                currentAnimals = currentAnimals.OrderByDescending(a => a.Name).ToList();

            // Set
            AnimalsListView.ItemsSource = currentAnimals;
            RecordsCountTextBlock.Text = "Выведено записей: " + currentAnimals.Count.ToString();
        }

        private void updateAnimalsSpecies()
        {
            var types = CircusEntities.getContext().AnimalsType.OrderBy(et => et.ID).ToList();
            types.Insert(0, new AnimalsType { ID = 0, Name = "Все" });
            FilterSpeciesComboBox.ItemsSource = types;
            FilterSpeciesComboBox.SelectedIndex = 0;
        }

        public AnimalsPage()
        {
            InitializeComponent();

            updateAnimalsSpecies();
            FilterStatusComboBox.SelectedIndex = 1;
            SortComboBox.SelectedIndex = 0;
        }

        private void DeleteAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (AnimalsListView.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Animals selectedAnimal = AnimalsListView.SelectedItem as Animals;
            if (selectedAnimal.Activities.Count > 0)
            {
                MessageBox.Show("Нельзя удалить животное, которое участвовало хотя бы в 1-м событии.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                    CircusEntities.getContext().Animals.Remove(selectedAnimal);
                    CircusEntities.getContext().SaveChanges();

                    updateAnimals();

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
            updateAnimals();
        }

        private void AddAnimal_Click(object sender, RoutedEventArgs e)
        {
            AddEditAnimalWindow window = new AddEditAnimalWindow(null);
            window.ShowDialog();

            if (window.DialogResult == true)
            {
                updateAnimals();
                updateAnimalsSpecies();
            }
        }

        private void EditAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (AnimalsListView.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для изменения.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddEditAnimalWindow window = new AddEditAnimalWindow(AnimalsListView.SelectedItem as Animals);
            window.ShowDialog();

            if (window.DialogResult == true)
            {
                updateAnimals();
                updateAnimalsSpecies();
            }
        }

        private void FilterStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            updateAnimals();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            updateAnimals();
        }

        private void FilterSpeciesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            updateAnimals();
        }
    }
}
