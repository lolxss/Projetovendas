using Projeto.Venda.Lolxss.Controle;
using Projeto.Venda.Lolxss.controller;
using Projeto.Venda.Lolxss.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Projeto.Venda.Lolxss.view
{
    public partial class relatorio : Form
    {
        ControleVenda controleVenda;
        Relatorio relatorioControle;
        public relatorio()
        {
            InitializeComponent();
            controleVenda = new ControleVenda();
            relatorioControle = new Relatorio();
        }

        private void gerarrelatorio_Click(object sender, EventArgs e)
        {
            int mes = Convert.ToInt32(this.lblmes.Text);
            int ano = Convert.ToInt32(this.lblano.Text);
            try
            {
                List<Vendas> lista = controleVenda.listarVendas(mes, ano);
                var documento = relatorioControle.gerarRelatorioMensal(lista);
                relatorioControle.salvarPdf(documento);
            }catch(Exception ex)
            {
                MessageBox.Show($"Erro ao gerar relatório: {ex.Message}");
            }
        }
    }
}
