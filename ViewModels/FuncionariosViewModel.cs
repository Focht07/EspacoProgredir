using EspacoProgredir.Helpers;
using System.Windows;

namespace EspacoProgredir.ViewModels
{
    public class FuncionariosViewModel : BaseViewModel
    {
        private readonly Services.MockDataService _mockDataService;
        private Models.Funcionario? _selectedFuncionario;
        private bool _isEditing;
        private bool _isAdding;
        private string _editNome = string.Empty;
        private string _editCargo = string.Empty;
        private string _editEmail = string.Empty;
        private string _editTelefone = string.Empty;

        public System.Collections.ObjectModel.ObservableCollection<Models.Funcionario> Funcionarios { get; set; }

        public Models.Funcionario? SelectedFuncionario
        {
            get => _selectedFuncionario;
            set
            {
                _selectedFuncionario = value;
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
                OnPropertyChanged(nameof(IsFormVisible));
            }
        }

        public bool IsAdding
        {
            get => _isAdding;
            set
            {
                _isAdding = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormVisible));
            }
        }

        public bool IsFormVisible => IsEditing || IsAdding;

        public string EditNome
        {
            get => _editNome;
            set { _editNome = value; OnPropertyChanged(); }
        }

        public string EditCargo
        {
            get => _editCargo;
            set { _editCargo = value; OnPropertyChanged(); }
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

        public RelayCommand AdicionarCommand { get; }
        public RelayCommand EditarCommand { get; }
        public RelayCommand ExcluirCommand { get; }
        public RelayCommand SalvarCommand { get; }
        public RelayCommand CancelarCommand { get; }

        public FuncionariosViewModel()
        {
            _mockDataService = new Services.MockDataService();
            Funcionarios = _mockDataService.GetFuncionarios();

            AdicionarCommand = new RelayCommand(_ =>
            {
                EditNome = string.Empty;
                EditCargo = string.Empty;
                EditEmail = string.Empty;
                EditTelefone = string.Empty;
                IsAdding = true;
            });

            EditarCommand = new RelayCommand(_ =>
            {
                if (SelectedFuncionario != null)
                {
                    EditNome = SelectedFuncionario.Nome;
                    EditCargo = SelectedFuncionario.Cargo;
                    EditEmail = SelectedFuncionario.Email;
                    EditTelefone = SelectedFuncionario.Telefone;
                    IsEditing = true;
                }
            }, _ => SelectedFuncionario != null);

            SalvarCommand = new RelayCommand(_ =>
            {
                if (IsAdding)
                {
                    var novo = new Models.Funcionario
                    {
                        Id = Funcionarios.Count + 1,
                        Nome = EditNome,
                        Cargo = EditCargo,
                        Email = EditEmail,
                        Telefone = EditTelefone
                    };
                    Funcionarios.Add(novo);
                    MessageBox.Show("Funcionário adicionado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else if (IsEditing && SelectedFuncionario != null)
                {
                    SelectedFuncionario.Nome = EditNome;
                    SelectedFuncionario.Cargo = EditCargo;
                    SelectedFuncionario.Email = EditEmail;
                    SelectedFuncionario.Telefone = EditTelefone;

                    // Refresh the collection to update UI
                    int index = Funcionarios.IndexOf(SelectedFuncionario);
                    Funcionarios.RemoveAt(index);
                    Funcionarios.Insert(index, SelectedFuncionario);

                    MessageBox.Show("Funcionário atualizado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                IsAdding = false;
                IsEditing = false;
            });

            CancelarCommand = new RelayCommand(_ =>
            {
                IsAdding = false;
                IsEditing = false;
                EditNome = string.Empty;
                EditCargo = string.Empty;
                EditEmail = string.Empty;
                EditTelefone = string.Empty;
            });

            ExcluirCommand = new RelayCommand(_ =>
            {
                if (SelectedFuncionario != null)
                {
                    var result = MessageBox.Show($"Deseja realmente excluir o funcionário '{SelectedFuncionario.Nome}'?",
                        "Confirmar Exclusão", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        Funcionarios.Remove(SelectedFuncionario);
                        MessageBox.Show("Funcionário excluído com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }, _ => SelectedFuncionario != null);
        }
    }
}
