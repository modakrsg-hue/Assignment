using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Assignment.Models;

namespace Assignment.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<UserModel> Users { get; set; } = new ObservableCollection<UserModel>();
       
        private string _userName = string.Empty;
        private int _age = 0;
        private UserModel _selectedUser;


        public string UserName
        {
            get { return _userName; }
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Age
        {
            get { return _age; }
            set
            {
                if (_age != value)
                {
                    _age = value;
                    OnPropertyChanged();
                }
            }
        }

        public UserModel SelectedUser
        {
            get { return _selectedUser; }
            set
            {
                if (_selectedUser != value)
                {
                    _selectedUser = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand AddCommand { get; private set; }
        public ICommand RemoveCommand { get; private set; }

        public MainViewModel()
        {
            Users.Add(new UserModel { Name = "Walter White", Age = 42 });
            Users.Add(new UserModel { Name = "George II.", Age = 68 });
            Users.Add(new UserModel { Name = "Issac Newton", Age = 39 });
            AddCommand = new RelayCommand(o => AddUser(), o => !string.IsNullOrWhiteSpace(UserName) );
            RemoveCommand = new RelayCommand(o => RemoveUser(), o => SelectedUser != null);
            UpdateUserCount();
        }

        public void AddUser()
        {
            Users.Add(new UserModel { Name = UserName.Trim(),Age=Age });
            UserName = string.Empty;
            Age = 0;
            UpdateUserCount();
        }

        private void RemoveUser()
        {
            if (SelectedUser != null)
            {
                Users.Remove(SelectedUser);
            }
            UpdateUserCount();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        private int _userCount;
        public int UserCount
        {
            get { return _userCount; }
            set
            {
                _userCount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(UserCountText)); 
            }
        }

        public string UserCountText => $"Count: {UserCount}";

        private void UpdateUserCount()
        {
            UserCount = Users.Count;
        }



    }
}
