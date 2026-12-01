using System;
using System.Collections.Generic;
using System.Data.Metadata.Edm;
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
using System.Text.RegularExpressions;

namespace MurzayanovCircus
{
    /// <summary>
    /// Логика взаимодействия для AddEditStaffWindow.xaml
    /// </summary>
    public partial class AddEditStaffWindow : Window
    {
        private Staff _currentActor;

        public AddEditStaffWindow(Staff selectedActor)
        {
            InitializeComponent();

            if (selectedActor != null)
            {
                _currentActor = selectedActor;
                if (selectedActor.IsActive) ActiveStatusRadioButton.IsChecked = true;
                else InActiveStatusRadioButton.IsChecked = true;
            }
            else
            {
                _currentActor = new Staff();
            }

            this.DataContext = _currentActor;

            // Для артистов-участников хотя бы 1 события запрещаем изменять ФИО
            //if (_currentActor.InActivitiesCount > 0)
            //{
            //    SurnameTextBox.IsEnabled = false;
            //    NameTextBox.IsEnabled = false;
            //    PatronymicTextBox.IsEnabled = false;
            //}
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string surnameText = SurnameTextBox.Text.Trim();
            string nameText = NameTextBox.Text.Trim();
            string patronymicText = PatronymicTextBox.Text.Trim();
            string phoneText = Regex.Replace(PhoneTextBox.Text, @"\D", "");
            string loginText = LoginTextBox.Text.Trim();
            string passwordText = PasswordTextBox.Text.Trim();

            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(surnameText)) errors.AppendLine("Введите фамилию.");
            if (string.IsNullOrWhiteSpace(nameText)) errors.AppendLine("Введите имя.");
            if (string.IsNullOrWhiteSpace(loginText)) errors.AppendLine("Введите логин.");
            if (string.IsNullOrWhiteSpace(passwordText)) errors.AppendLine("Введите пароль.");
            if (phoneText.Length != 11 || (phoneText[0] != '7' && phoneText[0] != '8')) errors.AppendLine("Телефон должен быть длинной в 11 цифр и также должен быть российским(иметь 7 или 8 в начале).");   

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибки", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Вручную перезаписываем очищенные данные
            _currentActor.Surname = surnameText;
            _currentActor.Name = nameText;
            _currentActor.Patronymic = patronymicText;
            _currentActor.Phone = phoneText;
            _currentActor.Login = loginText;
            _currentActor.Password = passwordText;

            try
            {
                phoneText = "7" + phoneText.Substring(1);

                _currentActor.Surname = surnameText;
                _currentActor.Name = nameText;
                _currentActor.Patronymic = string.IsNullOrWhiteSpace(patronymicText) ? null : patronymicText;
                _currentActor.Phone = phoneText;
                _currentActor.Login = loginText;
                _currentActor.Password = passwordText;

                _currentActor.RoleID = 1; // Артист

                // Если это новый сотрудник (ID == 0), генерируем ID и добавляем в контекст
                if (_currentActor.ID == 0)
                {
                    _currentActor.ID = CircusEntities.getContext().Staff.Any() ? CircusEntities.getContext().Staff.Max(s => s.ID) + 1 : 1;
                    CircusEntities.getContext().Staff.Add(_currentActor);
                }
                _currentActor.IsActive = ActiveStatusRadioButton.IsChecked == true;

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
