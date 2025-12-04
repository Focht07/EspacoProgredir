using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using EspacoProgredir.Models;

namespace EspacoProgredir.Services
{
    public class MockDataService
    {
        public ObservableCollection<Cliente> GetClientes()
        {
            return new ObservableCollection<Cliente>
            {
                new Cliente { Id = 1, Nome = "João Silva", Senha = "123", Email = "joao@email.com", Telefone = "11999999999", DataCadastro = DateTime.Now.AddMonths(-1) },
                new Cliente { Id = 2, Nome = "Maria Santos", Senha = "456", Email = "maria@email.com", Telefone = "11888888888", DataCadastro = DateTime.Now.AddDays(-15) },
                new Cliente { Id = 3, Nome = "Pedro Oliveira", Senha = "789", Email = "pedro@email.com", Telefone = "11777777777", DataCadastro = DateTime.Now.AddDays(-5) }
            };
        }

        public ObservableCollection<Funcionario> GetFuncionarios()
        {
            return new ObservableCollection<Funcionario>
            {
                new Funcionario { Id = 1, Nome = "Ana Costa", Cargo = "Gerente", Email = "ana@empresa.com", Telefone = "11999991111" },
                new Funcionario { Id = 2, Nome = "Carlos Souza", Cargo = "Atendente", Email = "carlos@empresa.com", Telefone = "11888882222" },
                new Funcionario { Id = 3, Nome = "Fernanda Lima", Cargo = "Especialista", Email = "fernanda@empresa.com", Telefone = "11777773333" }
            };
        }

        public ObservableCollection<Servico> GetServicos()
        {
            return new ObservableCollection<Servico>
            {
                new Servico { Id = 1, Nome = "Consulta Inicial", Descricao = "Avaliação inicial do cliente", Duracao = 60, Preco = 150.00m },
                new Servico { Id = 2, Nome = "Terapia", Descricao = "Sessão de terapia individual", Duracao = 50, Preco = 120.00m },
                new Servico { Id = 3, Nome = "Massagem", Descricao = "Massagem relaxante", Duracao = 45, Preco = 100.00m }
            };
        }

        public ObservableCollection<Agendamento> GetAgendamentos()
        {
            return new ObservableCollection<Agendamento>
            {
                new Agendamento { Id = 1, ClienteId = 1, ServicoId = 1, Data = DateTime.Now.AddHours(2), Status = "Confirmado", NomeCliente = "João Silva", NomeServico = "Consulta Inicial", NomeFuncionario = "Fernanda Lima" },
                new Agendamento { Id = 2, ClienteId = 2, ServicoId = 2, Data = DateTime.Now.AddDays(1), Status = "Pendente", NomeCliente = "Maria Santos", NomeServico = "Terapia", NomeFuncionario = "Fernanda Lima" },
                new Agendamento { Id = 3, ClienteId = 3, ServicoId = 3, Data = DateTime.Now.AddDays(2), Status = "Cancelado", NomeCliente = "Pedro Oliveira", NomeServico = "Massagem", NomeFuncionario = "Carlos Souza" }
            };
        }
    }
}
