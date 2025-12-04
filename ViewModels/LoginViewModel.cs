using EspacoProgredir.Helpers;
using EspacoProgredir.Services;
using System.Windows;
using System.Windows.Input;

namespace EspacoProgredir.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthenticationService _authService;
        private readonly MainViewModel _mainViewModel;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
                ErrorMessage = string.Empty;
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                ErrorMessage = string.Empty;
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel(MainViewModel mainViewModel)
        {
            _authService = new AuthenticationService();
            _mainViewModel = mainViewModel;
            LoginCommand = new RelayCommand(ExecuteLogin);
        }

        private void ExecuteLogin(object? parameter)
        {
            // Note: For PasswordBox, binding directly is not secure/standard in WPF without helpers.
            // For simplicity in this mock, we might expect the view to pass the password or bind to a helper.
            // However, to keep it simple for now, we will assume Password is bound (using a helper or simple binding for non-critical apps).
            // BETTER APPROACH: Pass PasswordBox as parameter.

            var passwordBox = parameter as System.Windows.Controls.PasswordBox;
            var password = passwordBox != null ? passwordBox.Password : Password;

            if (_authService.Login(Username, password))
            {
                _mainViewModel.IsLoggedIn = true;
                _mainViewModel.NavigateToDashboard();
            }
            else
            {
                ErrorMessage = "Usuário ou senha inválidos.";
            }
        }
    }
}
