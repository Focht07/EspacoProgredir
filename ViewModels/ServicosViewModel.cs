using EspacoProgredir.Helpers;

namespace EspacoProgredir.ViewModels
{
    public class ServicosViewModel : BaseViewModel
    {
        private readonly Services.MockDataService _mockDataService;

        public System.Collections.ObjectModel.ObservableCollection<Models.Servico> Servicos { get; set; }

        public RelayCommand EditarCommand { get; }
        public RelayCommand ExcluirCommand { get; }

        public ServicosViewModel()
        {
            _mockDataService = new Services.MockDataService();
            Servicos = _mockDataService.GetServicos();

            EditarCommand = new RelayCommand(param =>
            {
                if (param is Models.Servico servico)
                {
                    servico.Nome += " (Editado)";
                    int index = Servicos.IndexOf(servico);
                    Servicos.RemoveAt(index);
                    Servicos.Insert(index, servico);
                }
            });

            ExcluirCommand = new RelayCommand(param =>
            {
                if (param is Models.Servico servico)
                {
                    Servicos.Remove(servico);
                }
            });
        }
    }
}
