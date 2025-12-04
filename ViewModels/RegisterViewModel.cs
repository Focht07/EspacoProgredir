using EspacoProgredir.Data;
using EspacoProgredir.Helpers;
using EspacoProgredir.Models;
using System.Windows;
using System.Windows.Input;

namespace EspacoProgredir.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private string _name = string.Empty;
        private string _username = string.Empty;
        private string _role = string.Empty;
        private string _email = string.Empty;
        private string _phone = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private readonly MainViewModel _mainViewModel;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public string Role
        {
            get => _role;
            set { _role = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand RegisterCommand { get; }
        public ICommand CancelCommand { get; }

        public RegisterViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            RegisterCommand = new RelayCommand(Register);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void Register(object? parameter)
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Por favor, preencha todos os campos obrigatórios.";
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    // Ensure DB is created
                    context.Database.EnsureCreated();

                    var user = new User
                    {
                        Name = Name,
                        Username = Username,
                        Role = Role,
                        Email = Email,
                        Phone = Phone,
                        Password = Password // Note: Should be hashed in production
                    };

                    context.Users.Add(user);
                    context.SaveChanges();
                }

                MessageBox.Show("Usuário cadastrado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                _mainViewModel.TelaAtual = new EspacoProgredir.View.LoginView { DataContext = new LoginViewModel(_mainViewModel) };
            }
            catch (System.Exception ex)
            {
                ErrorMessage = $"Erro ao salvar usuário: {ex.Message}";
            }
        }

        private void Cancel(object? parameter)
        {
            _mainViewModel.TelaAtual = new View.LoginView { DataContext = new LoginViewModel(_mainViewModel) };
        }
    }
}
