using Projeto.Venda.Lolxss.Controle;
using Projeto.Venda.Lolxss.controller;
using Projeto.Venda.Lolxss.model;
using Projeto.Venda.Lolxss.view;
using QuestPDF.Infrastructure;
namespace Projeto.Venda.Lolxss
{
    internal static class Programa
    {
        [STAThread]
        static void Main()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            //ApplicationConfiguration.Initialize();

            ////Application.Run(new frmCadastroVenda());
            //////List<Item> itens = new List<Item>();
            //////itens.Add(
            //////    new Item
            //////    {
            //////        nomeProduto = "Pera",
            //////        preco = 350,
            //////        quantidade = 4,
            //////    }
            //////);
            //////var documento = relatorio.gerarNota(itens);
            //////relatorio.salvarPdf(documento);
            //ControleVenda vendaControle = new ControleVenda();
            //List<Vendas> lista = vendaControle.listarVendas(10, 2026);
            //Relatorio relatorio = new Relatorio();
            //var documento = relatorio.gerarRelatorioMensal(lista);
            //relatorio.salvarPdf(documento);


            while (true) 
            { 
             using (FrmSessão sessão = new FrmSessão())
             {
                if (sessão.ShowDialog() != DialogResult.OK)
                {
                        break;
                    //Application.Run(new FrmSistemaPrincipal());


                }
             }
                using (FrmSistemaPrincipal principal = new FrmSistemaPrincipal())
                {
                    Application.Run(principal);
                    if(principal.DialogResult != DialogResult.Retry)
                    {
                        break;
                    }
                }



            }


        }
    }
}