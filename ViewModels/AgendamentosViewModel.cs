using EspacoProgredir.Helpers;
using System.Windows;

namespace EspacoProgredir.ViewModels
{
    public class AgendamentosViewModel : BaseViewModel
    {
        private readonly Services.MockDataService _mockDataService;
        private Models.Agendamento? _selectedAgendamento;
        private bool _isEditing;
        private string _editStatus = string.Empty;

        public System.Collections.ObjectModel.ObservableCollection<Models.Agendamento> Agendamentos { get; set; }

        public Models.Agendamento? SelectedAgendamento
        {
            get => _selectedAgendamento;
            set
            {
                _selectedAgendamento = value;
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

        public string EditStatus
        {
            get => _editStatus;
            set { _editStatus = value; OnPropertyChanged(); }
        }

        public RelayCommand EditarCommand { get; }
        public RelayCommand ExcluirCommand { get; }
        public RelayCommand SalvarCommand { get; }
        public RelayCommand CancelarCommand { get; }

        public AgendamentosViewModel()
        {
            _mockDataService = new Services.MockDataService();
            Agendamentos = _mockDataService.GetAgendamentos();

            EditarCommand = new RelayCommand(_ =>
            {
                if (SelectedAgendamento != null)
                {
                    EditStatus = SelectedAgendamento.Status;
                    IsEditing = true;
                }
            }, _ => SelectedAgendamento != null);

            SalvarCommand = new RelayCommand(_ =>
            {
                if (SelectedAgendamento != null)
                {
                    SelectedAgendamento.Status = EditStatus;

                    // Refresh the collection to update UI
                    int index = Agendamentos.IndexOf(SelectedAgendamento);
                    Agendamentos.RemoveAt(index);
                    Agendamentos.Insert(index, SelectedAgendamento);

                    IsEditing = false;
                    MessageBox.Show("Agendamento atualizado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            });

            CancelarCommand = new RelayCommand(_ =>
            {
                IsEditing = false;
                EditStatus = string.Empty;
            });

            ExcluirCommand = new RelayCommand(_ =>
            {
                if (SelectedAgendamento != null)
                {
                    var result = MessageBox.Show($"Deseja realmente excluir o agendamento do cliente '{SelectedAgendamento.NomeCliente}'?",
                        "Confirmar Exclusão", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        Agendamentos.Remove(SelectedAgendamento);
                        MessageBox.Show("Agendamento excluído com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }, _ => SelectedAgendamento != null);
        }
    }
}
