using System;

namespace EspacoProgredir.Models
{
    public class Agendamento
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int ServicoId { get; set; }
        public DateTime Data { get; set; }
        public string Status { get; set; } = "Pendente";
        
        // Propriedades de navegação (opcional, mas útil para exibição se não fizermos join manual)
        public string NomeCliente { get; set; } = "";
        public string NomeServico { get; set; } = "";
        public string NomeFuncionario { get; set; } = "";
    }
}
