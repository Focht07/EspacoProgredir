using EspacoProgredir.Helpers;
using EspacoProgredir.View;


namespace EspacoProgredir.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private object _telaAtual;
        private bool _isLoggedIn;

        public object TelaAtual
        {
            get => _telaAtual;
            set
            {
                _telaAtual = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set
            {
                _isLoggedIn = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand AbrirDashboard { get; }
        public RelayCommand AbrirClientes { get; }
        public RelayCommand AbrirFuncionarios { get; }
        public RelayCommand AbrirServicos { get; }
        public RelayCommand AbrirAgendamentos { get; }
        public RelayCommand SairCommand { get; }

        public MainViewModel()
        {
            AbrirDashboard = new RelayCommand(_ => TelaAtual = new DashboardView());
            AbrirClientes = new RelayCommand(_ => TelaAtual = new ClientesView());
            AbrirFuncionarios = new RelayCommand(_ => TelaAtual = new FuncionariosView());
            AbrirServicos = new RelayCommand(_ => TelaAtual = new ServicosView());
            AbrirAgendamentos = new RelayCommand(_ => TelaAtual = new AgendamentosView());

            SairCommand = new RelayCommand(_ =>
            {
                IsLoggedIn = false;
                TelaAtual = new LoginViewModel(this); // Or View, but VM handles logic
                // Actually, we should set the View bound to the LoginViewModel
                TelaAtual = new LoginView { DataContext = new LoginViewModel(this) };
            });

            // Start with Login Screen
            IsLoggedIn = false;
            TelaAtual = new LoginView { DataContext = new LoginViewModel(this) };
        }

        public void NavigateToDashboard()
        {
            TelaAtual = new DashboardView();
        }
    }
}
