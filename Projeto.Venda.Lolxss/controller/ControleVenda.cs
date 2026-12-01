using Projeto.Venda.Lolxss.model;
using Projeto.Venda.Lolxss.repository;
using System;
using System.Collections.Generic;
using System.Text;



namespace Projeto.Venda.Lolxss.Controle
{
    
    internal class ControleVenda
    {
        RepositorioVenda venda;
        ControleFuncionario ControleFuncionario;

        public ControleVenda()
        {
            ControleFuncionario = new ControleFuncionario();
            venda = new RepositorioVenda();
        }

        public bool cadastrarVenda(List<Item>itens)
        {
            Funcionario? Employee = ControleFuncionario.UsuarioAutenticado();
            if (Employee == null)
            {
                throw new Exception("usuario nao autenticado");


            }
            int id_funcionario = Employee.id_funcionario;
            Vendas venda = new Vendas
            {
                id_funcionario = id_funcionario,
                itens = itens
            };
            return true;
        }

        public List<Vendas> listarVendas(int mes, int ano)
        {
            if (mes < 1 || mes > 12)
            {
                throw new Exception("Mês inválido. O mês deve estar entre 1 e 12.");
            }
            return venda.listarVendas(mes, ano);

        }


    }
}
