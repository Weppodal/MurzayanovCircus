using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace MurzayanovCircus
{
    /// <summary>
    /// Логика взаимодействия для AddEditEventWindow.xaml
    /// </summary>
    public partial class AddEditEventWindow : Window
    {
        private Events _currentEvent;
        private int? _eventID;

        DateTime minDateTime = DateTime.Now;

        private ObservableCollection<Staff> _selectedActors = new ObservableCollection<Staff>();
        private ObservableCollection<Animals> _selectedAnimals = new ObservableCollection<Animals>();
        private ObservableCollection<Equipment> _selectedEquipment = new ObservableCollection<Equipment>();

        public AddEditEventWindow(int? eventID)
        {
            InitializeComponent();

            // Привязываем ObservableCollection к ListBox'ам
            ActorsListView.ItemsSource = _selectedActors;
            AnimalsListView.ItemsSource = _selectedAnimals;
            EquipmentListView.ItemsSource = _selectedEquipment;

            // Загрузка данных в ComboBox'ы.
            PlaceComboBox.ItemsSource = CircusEntities.getContext().Travels.ToList();

            EventTypeComboBox.ItemsSource = CircusEntities.getContext().EventType.ToList();

            AllActorsComboBox.ItemsSource = CircusEntities.getContext().Staff.Where(p => p.RoleID == 1).ToList();
            AllAnimalsComboBox.ItemsSource = CircusEntities.getContext().Animals.ToList();
            AllEquipmentComboBox.ItemsSource = CircusEntities.getContext().Equipment.ToList();

            if (eventID != null)
            {
                _eventID = eventID;
                _currentEvent = CircusEntities.getContext().Events.FirstOrDefault(p => p.ID == eventID);

                EventIDTextBox.Text = _currentEvent.ID.ToString();
                DurationTextBox.Text = _currentEvent.Duration.ToString();
                StartDateDatePicker.SelectedDate = _currentEvent.StartTime;
                StartTimeTextBox.Text = _currentEvent.StartTime.ToString("HH:mm");
                PlaceComboBox.SelectedValue = _currentEvent.PlaceID;
                EventTypeComboBox.SelectedValue = _currentEvent.EventTypeID;
            }
            else
            {
                _currentEvent = new Events();

                int newId = CircusEntities.getContext().Events.Any() ? CircusEntities.getContext().Events.Max(p => p.ID) + 1 : 1;
                EventIDTextBox.Text = newId.ToString();
                StartDateDatePicker.SelectedDate = minDateTime.AddDays(1);
            }

            var dbActivities = CircusEntities.getContext().Activities.Where(p => p.EventID == eventID).ToList();

            // Переносим данные в ObservableCollection
            foreach (var act in dbActivities.Where(a => a.ActorID != null).Select(a => a.Staff).Distinct())
                _selectedActors.Add(act);

            foreach (var act in dbActivities.Where(a => a.AnimalID != null).Select(a => a.Animals).Distinct())
                _selectedAnimals.Add(act);

            foreach (var act in dbActivities.Where(a => a.EquipmentID != null).Select(a => a.Equipment).Distinct())
                _selectedEquipment.Add(act);
        }

        private void AddActorButton_Click(object sender, RoutedEventArgs e)
        {
            if (AllActorsComboBox.SelectedItem is Staff selectedActor)
            {
                if (!_selectedActors.Contains(selectedActor))
                    _selectedActors.Add(selectedActor);
            }
        }

        private void AddAnimalButton_Click(object sender, RoutedEventArgs e)
        {
            if (AllAnimalsComboBox.SelectedItem is Animals selectedAnimal)
            {
                if (!_selectedAnimals.Contains(selectedAnimal))
                    _selectedAnimals.Add(selectedAnimal);
            }
        }

        private void AddEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (AllEquipmentComboBox.SelectedItem is Equipment selectedEquip)
            {
                if (!_selectedEquipment.Contains(selectedEquip))
                    _selectedEquipment.Add(selectedEquip);
            }
        }

        private void RemoveActorButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Staff actor = button.DataContext as Staff;
            _selectedActors.Remove(actor);
        }

        private void RemoveAnimalButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Animals animal = button.DataContext as Animals;
            _selectedAnimals.Remove(animal);
        }

        private void RemoveEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Equipment equipment = button.DataContext as Equipment;
            _selectedEquipment.Remove(equipment);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация полей
            var selectedPlace = PlaceComboBox.SelectedItem as Travels;
            var selectedType = EventTypeComboBox.SelectedItem as EventType;

            StringBuilder errors = new StringBuilder();
            
            if (selectedPlace == null)
                errors.Append("Пожалуйста, выберите место проведения!\n");
            if (selectedType == null)
                errors.Append("Пожалуйста, выберите тип события!\n");
            if (!int.TryParse(DurationTextBox.Text, out int duration))
                errors.Append("Длительность должна быть числом!\n");
            if (StartDateDatePicker.SelectedDate < DateTime.Now)
                errors.Append("Время проведения события должна быть не раньше сегоднешнего дня!\n");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Препредежние", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_selectedActors.Count <= 0 && _selectedAnimals.Count <= 0 && _selectedEquipment.Count <= 0)
                {
                    if (MessageBox.Show("Вы точно хотите оставить список артистов, животных и оборудования пустыми?", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No)
                        return;
                }

                // 1. Собираем дату и время воедино
                DateTime date = StartDateDatePicker.SelectedDate ?? DateTime.Now;
                if (TimeSpan.TryParse(StartTimeTextBox.Text, out TimeSpan time))
                {
                    date = date.Date + time;
                }

                // 2. Заполняем свойства сущности Events
                _currentEvent.ID = int.Parse(EventIDTextBox.Text);
                _currentEvent.PlaceID = selectedPlace.ID;
                _currentEvent.EventTypeID = selectedType.ID;
                _currentEvent.StartTime = date;
                _currentEvent.Duration = duration;

                // Ищем пересекующиеся по времени события
                var overlappingEventsIds = CircusEntities.getContext().Events.Where(ev => ev.ID != _currentEvent.ID).ToList()
                .Where(ev => date < ev.StartTime.AddMinutes(ev.Duration + 30) && date.AddMinutes(duration + 30) > ev.StartTime)
                .Select(ev => ev.ID).ToList();

                if (overlappingEventsIds.Any())
                {
                    // Проверяем нет ли уже событий в по этому адресу и не попадает ли время этого события во время других событий в этом месте(+перерыв 30 минут)

                    if (CircusEntities.getContext().Events.Any(ev => overlappingEventsIds.Contains(ev.ID) && ev.PlaceID == selectedPlace.ID))
                    {
                        MessageBox.Show("По этому адресу в это время уже назначено другое событие", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Проверяем, нет ли в событиях с таким же временем такие же артисты, животные и оборудование

                    StringBuilder conflictErrors = new StringBuilder();

                    var busyActivities = CircusEntities.getContext().Activities.Where(a => overlappingEventsIds.Contains(a.EventID)).ToList();

                    var overlappedActorsFIOs = _selectedActors.Where(a => busyActivities.Where(ac => ac.ActorID != null).Select(ac => ac.ActorID).Contains(a.ID)).Select(a => a.FIO).ToList();
                    var overlappedAnimalsNames = _selectedAnimals.Where(a => busyActivities.Where(ac => ac.AnimalID != null).Select(ac => ac.AnimalID).Contains(a.ID)).Select(a => a.Name).ToList();
                    var overlappedEquipmentNames = _selectedEquipment.Where(eq => busyActivities.Where(ac => ac.EquipmentID != null).Select(ac => ac.EquipmentID).Contains(eq.ID)).Select(eq => eq.Name).ToList();

                    if (overlappedActorsFIOs.Any())
                        conflictErrors.AppendLine("Следующие артисты уже участвуют в других событиях в это время: " +string.Join(", ", overlappedActorsFIOs));
                    if (overlappedAnimalsNames.Any())
                        conflictErrors.AppendLine("Следующие животные уже участвуют в других событиях в это время: " + string.Join(", ", overlappedAnimalsNames));
                    if (overlappedEquipmentNames.Any())
                        conflictErrors.AppendLine("Следующие оборудование уже используется в других событиях в это время: " + string.Join(", ", overlappedEquipmentNames));

                    if (conflictErrors.Length > 0)
                    {
                        MessageBox.Show(conflictErrors.ToString(), "Конфликт расписания", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }    
                }

                // Если это новое событие — добавляем в контекст
                if (_eventID == null || _eventID == 0)
                {
                    CircusEntities.getContext().Events.Add(_currentEvent);
                }

                // Сохраняем Event, чтобы гарантировать существование ID
                CircusEntities.getContext().SaveChanges();

                // 3. Обновляем таблицу связей Activities
                // Если редактировали — сначала удалим старые связи для этого события
                if (_eventID != null && _eventID > 0)
                {
                    var oldActivities = CircusEntities.getContext().Activities.Where(a => a.EventID == _currentEvent.ID).ToList();
                    foreach (var activity in oldActivities)
                    {
                        CircusEntities.getContext().Activities.Remove(activity);
                    }
                    CircusEntities.getContext().SaveChanges();
                }

                // 4. Генерируем новые строки в Activities.
                // Так как списки могут быть разной длины, находим самый длинный из них,
                // чтобы создать нужное количество строк в базе данных.
                //int maxRows = Math.Max(
                //    Math.Max(_selectedActors.Count, _selectedAnimals.Count),
                //    Math.Max(_selectedEquipment.Count, _selectedInstallers.Count)
                //);

                int maxRows = Math.Max(_selectedActors.Count, _selectedAnimals.Count);

                // Если пользователь создал пустое событие без артистов/реквизита, создаем хотя бы 1 пустую запись связи
                if (maxRows == 0) maxRows = 1;

                int startActivitiesId = CircusEntities.getContext().Activities.Any() ? CircusEntities.getContext().Activities.Max(a => a.ID) + 1 : 1;

                for (int i = 0; i < maxRows; i++)
                {
                    var newActivity = new Activities
                    {
                        ID = startActivitiesId++,
                        EventID = _currentEvent.ID,
                        // Берем элемент по индексу, если он существует в коллекции, иначе пишем null
                        ActorID = i < _selectedActors.Count ? _selectedActors[i].ID : (int?)null,
                        AnimalID = i < _selectedAnimals.Count ? _selectedAnimals[i].ID : (int?)null,
                        EquipmentID = i < _selectedEquipment.Count ? _selectedEquipment[i].ID : (int?)null,
                    };

                    CircusEntities.getContext().Activities.Add(newActivity);
                }

                CircusEntities.getContext().SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true; // Закрывает окно и сообщает главной странице об успехе
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}\n{ex.InnerException?.Message}",
                                "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
