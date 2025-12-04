using EspacoProgredir.Helpers;

namespace EspacoProgredir.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly Services.MockDataService _mockDataService;

        public int TotalAgendamentosHoje { get; set; }
        public int ProximosAgendamentos { get; set; }
        public int TotalClientes { get; set; }

        public DashboardViewModel()
        {
            _mockDataService = new Services.MockDataService();
            var agendamentos = _mockDataService.GetAgendamentos();
            
            // Lógica simples para exemplo
            TotalAgendamentosHoje = System.Linq.Enumerable.Count(agendamentos, a => a.Data.Date == System.DateTime.Today);
            ProximosAgendamentos = System.Linq.Enumerable.Count(agendamentos, a => a.Data > System.DateTime.Now);
            TotalClientes = _mockDataService.GetClientes().Count;
        }
    }
}
