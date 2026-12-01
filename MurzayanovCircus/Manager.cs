using System;
using System.Windows.Controls;

namespace MurzayanovCircus
{
    internal class Manager
    {
        public static event Action UserChanged;

        private static Staff _currentUser;

        public static Frame MainFrame { get; set; }
        public static Staff CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;

                UserChanged.Invoke();
            }
        }
    }
}
