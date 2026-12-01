using System;
using System.Collections.Generic;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MurzayanovCircus
{
    /// <summary>
    /// Логика взаимодействия для EventsPage.xaml
    /// </summary>
    public partial class EventsPage : Page
    {
        public class GroupedActivity
        {
            public Events Event { get; set; }
            public string EventTypeName { get; set; }
            public DateTime StartTime { get; set; }
            public string Adress { get; set; }
            public int Duration { get; set; }

            public List<Staff> ActorsList { get; set; }
            public List<Animals> AnimalsList { get; set; }
            public List<Equipment> EquipmentList { get; set; }
        }

        private bool isStaffMatched(Staff staff, string searchText)
        {
            if (staff == null) return false;

            return staff.Surname.ToLower().Contains(searchText)
                || staff.Name.ToLower().Contains(searchText)
                || (staff.Patronymic ?? "").ToLower().Contains(searchText);
        }

        private void updateActivities()
        {
            DateTime now = DateTime.Now;

            var currentActivities = CircusEntities.getContext().Activities.ToList();

            // Group data
            var groupedActivities = currentActivities.GroupBy(p => p.EventID).Select(p =>
            {
                return new GroupedActivity
                {
                    Event = p.First().Events,
                    EventTypeName = p.First().Events.EventType.Name,
                    StartTime = p.First().Events.StartTime,
                    Adress = p.First().Events.Travels.Address,
                    Duration = p.First().Events.Duration,

                    ActorsList = p.Where(a => (a.Staff != null)).Select(a => a.Staff).ToList(),
                    AnimalsList = p.Where(a => (a.Animals != null)).Select(a => a.Animals).ToList(),
                    EquipmentList = p.Where(a => (a.Equipment != null)).Select(a => a.Equipment).ToList(),
                };
            }).ToList();

            if (!(Manager.CurrentUser.RoleID > 1))
                groupedActivities = groupedActivities.Where(ga => ga.ActorsList.Contains(Manager.CurrentUser)).ToList();

            // Filter
            if (filterTypeComboBox.SelectedIndex > 0)
            {
                groupedActivities = groupedActivities.Where(p => (p.Event.EventTypeID == filterTypeComboBox.SelectedIndex)).ToList();
            }

            if (filterTimeComboBox.SelectedIndex == 1)
                groupedActivities = groupedActivities.Where(p => (p.Event.StartTime >= now)).ToList();
            else if (filterTimeComboBox.SelectedIndex == 2)
                groupedActivities = groupedActivities.Where(p => (p.Event.StartTime < now)).ToList();

            // Search
            string searchText = SearchTextBox.Text.ToLower().Replace(" ", "");

            //MessageBox.Show(groupedActivities.First().ActorsList.Select(a => a.Surname).ToList().ToString());

            groupedActivities = groupedActivities.Where(p => 
            p.ActorsList.Select(a => a.Surname.ToLower()).Contains(searchText) 
            || p.ActorsList.Select(a => a.Name.ToLower()).Contains(searchText)
            || p.ActorsList.Select(a => a.Patronymic.ToLower()).Contains(searchText)
            || p.AnimalsList.Select(a => a.Name.ToLower()).Contains(searchText)
            || p.EquipmentList.Select(e => e.Name.ToLower()).Contains(searchText)
            || p.Adress.ToLower().Contains(searchText)).ToList();

            // Sort
            switch (SortComboBox.SelectedIndex)
            {
                case 0:
                    groupedActivities = groupedActivities
                        .OrderBy(p => p.StartTime < now) // Сначала будущие, затем прошедшие
                        .ThenBy(p => Math.Abs((p.StartTime - now).TotalSeconds)) // Ближайшие по времени
                        .ToList();
                    break;

                case 1:
                    groupedActivities = groupedActivities.OrderBy(p => p.Duration).ToList();
                    break;

                case 2:
                    groupedActivities = groupedActivities.OrderByDescending(p => p.Duration).ToList();
                    break;
                case 3:
                    groupedActivities = groupedActivities.OrderBy(p => p.ActorsList.Count).ToList();
                    break;
                case 4:
                    groupedActivities = groupedActivities.OrderByDescending(p => p.ActorsList.Count).ToList();
                    break;
                case 5:
                    groupedActivities = groupedActivities.OrderBy(p => p.Event.ID).ToList();
                    break;
            }

            ActivitiesListView.ItemsSource = groupedActivities;

            RecordsCountTextBlock.Text = "Выведено записей: " + groupedActivities.Count;
        }

        public EventsPage()
        {
            InitializeComponent();
            filterTypeComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndex = 0;
            filterTimeComboBox.SelectedIndex = 0;

            if (!(Manager.CurrentUser.RoleID > 1))
                ActivitiesListView.ContextMenu = null;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            updateActivities();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            updateActivities();
        }

        private void filterTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            updateActivities();
        }
        private void filterTimeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            updateActivities();
        }

        private void DeleteEvent_Click(object sender, RoutedEventArgs e)
        {
            if (ActivitiesListView.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            GroupedActivity selectedActivity = ActivitiesListView.SelectedItem as GroupedActivity;
            if (selectedActivity.StartTime < DateTime.Now && selectedActivity.ActorsList.Count > 0 && selectedActivity.AnimalsList.Count > 0 && selectedActivity.EquipmentList.Count > 0)
            {
                MessageBox.Show("Нельзя удалить событие, в котором есть участники(артисты, животные и оборудование) и которое уже произошло.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                    int eventID = selectedActivity.Event.ID;
                    Events selectedEvent = CircusEntities.getContext().Events.First(p => p.ID == eventID);
                    List<Activities> selectedActivities = CircusEntities.getContext().Activities.Where(p => p.EventID == selectedEvent.ID).ToList();

                    foreach (Activities activity in selectedActivities)
                    {
                        CircusEntities.getContext().Activities.Remove(activity);
                    }
                    CircusEntities.getContext().Events.Remove(selectedEvent);
                    CircusEntities.getContext().SaveChanges();

                    updateActivities();

                    MessageBox.Show("Запись успешно удалена!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($" Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddEvent_Click(object sender, RoutedEventArgs e)
        {
            AddEditEventWindow addEditWindow = new AddEditEventWindow(null);
            if (addEditWindow.ShowDialog() == true)
                updateActivities();
        }

        private void EditEvent_Click(object sender, RoutedEventArgs e)
        {
            if (ActivitiesListView.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для редактирования.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            GroupedActivity selectedActivity = ActivitiesListView.SelectedItem as GroupedActivity;
            if (selectedActivity.StartTime < DateTime.Now)
            {
                MessageBox.Show("Событие, которое уже произошло нельзя редактировать.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int selectedEventID = selectedActivity.Event.ID;

            AddEditEventWindow addEditWindow = new AddEditEventWindow(selectedEventID);
            if (addEditWindow.ShowDialog() == true)
                updateActivities();
        }
    }
}
