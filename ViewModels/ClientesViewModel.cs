using EspacoProgredir.Helpers;
using System.Windows;

namespace EspacoProgredir.ViewModels
{
    public class ClientesViewModel : BaseViewModel
    {
        private readonly Services.MockDataService _mockDataService;
        private Models.Cliente? _selectedCliente;
        private bool _isEditing;
        private string _editNome = string.Empty;
        private string _editEmail = string.Empty;
        private string _editTelefone = string.Empty;

        public System.Collections.ObjectModel.ObservableCollection<Models.Cliente> Clientes { get; set; }

        public Models.Cliente? SelectedCliente
        {
            get => _selectedCliente;
            set
            {
                _selectedCliente = value;
                OnPropertyChanged();
                ((RelayCommand)EditarCommand).RaiseCanExecuteChanged();
                ((RelayCommand)ExcluirCommand).RaiseCanExecuteChanged();
            }
        }

        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                _isEditing = value;
                OnPropertyChanged();
            }
        }

        public string EditNome
        {
            get => _editNome;
            set { _editNome = value; OnPropertyChanged(); }
        }

        public string EditEmail
        {
            get => _editEmail;
            set { _editEmail = value; OnPropertyChanged(); }
        }

        public string EditTelefone
        {
            get => _editTelefone;
            set { _editTelefone = value; OnPropertyChanged(); }
        }

        public RelayCommand EditarCommand { get; }
        public RelayCommand ExcluirCommand { get; }
        public RelayCommand SalvarCommand { get; }
        public RelayCommand CancelarCommand { get; }

        public ClientesViewModel()
        {
            _mockDataService = new Services.MockDataService();
            Clientes = _mockDataService.GetClientes();

            EditarCommand = new RelayCommand(_ =>
            {
                if (SelectedCliente != null)
                {
                    EditNome = SelectedCliente.Nome;
                    EditEmail = SelectedCliente.Email;
                    EditTelefone = SelectedCliente.Telefone;
                    IsEditing = true;
                }
            }, _ => SelectedCliente != null);

            SalvarCommand = new RelayCommand(_ =>
            {
                if (SelectedCliente != null)
                {
                    SelectedCliente.Nome = EditNome;
                    SelectedCliente.Email = EditEmail;
                    SelectedCliente.Telefone = EditTelefone;

                    // Refresh the collection to update UI
                    int index = Clientes.IndexOf(SelectedCliente);
                    Clientes.RemoveAt(index);
                    Clientes.Insert(index, SelectedCliente);

                    IsEditing = false;
                    MessageBox.Show("Cliente atualizado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            });

            CancelarCommand = new RelayCommand(_ =>
            {
                IsEditing = false;
                EditNome = string.Empty;
                EditEmail = string.Empty;
                EditTelefone = string.Empty;
            });

            ExcluirCommand = new RelayCommand(_ =>
            {
                if (SelectedCliente != null)
                {
                    var result = MessageBox.Show($"Deseja realmente excluir o cliente '{SelectedCliente.Nome}'?",
                        "Confirmar Exclusão", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        Clientes.Remove(SelectedCliente);
                        MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }, _ => SelectedCliente != null);
        }
    }
}
