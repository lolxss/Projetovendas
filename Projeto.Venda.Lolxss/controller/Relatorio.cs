using Microsoft.VisualBasic.ApplicationServices;
using Projeto.Venda.Lolxss.Controle;
using Projeto.Venda.Lolxss.model;
using Projeto.Venda.Lolxss.repository;
using Projeto.Venda.Lolxss.view;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
namespace Projeto.Venda.Lolxss.controller
{
    internal class Relatorio
    {

        public Document gerarNota(List<Item> itens)
        {
            DateTime data = DateTime.Now;
            var documento = Document.Create(conteudo =>
            { // criando o documento

                conteudo.Page(pagina =>
                {

                    pagina.Size(PageSizes.A6);
                    pagina.PageColor(QuestPDF.Infrastructure.Color.FromHex("f7f7c7"));
                    pagina.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);

                    // repete em todas as paginas.
                    pagina.Header().Column(coluna =>
                    {
                        coluna.Item().PaddingBottom(8).AlignCenter().Text("Cupom de Venda").FontSize(19);
                        coluna.Item().AlignLeft().Text("Empresa: ...").FontSize(10);
                        coluna.Item().AlignLeft().Text("CNPJ: ...").FontSize(10);
                        coluna.Item().LineHorizontal(2);
                        coluna.Item().AlignCenter().Text("Hollow Nest").Bold();
                        coluna.Item().AlignCenter().Text("Panteão - 1001 - Sorocaba/SP");

                    });
                    //conteudo principal
                    pagina.Content().Column(coluna =>
                    {
                        //cabeçalho dos itens
                        coluna.Item().Row(linha =>
                        {
                            linha.RelativeItem(1).Text("Item").FontSize(7);
                            linha.RelativeItem(3).Text("Descrição").FontSize(7);
                            linha.RelativeItem().Text("Qtd").FontSize(7);
                            linha.RelativeItem().Text("preço").FontSize(7);
                            linha.RelativeItem().Text("Total").FontSize(7);
                        });
                        //itens da venda
                        coluna.Item().LineHorizontal(0.5f);
                        for (int i = 0; i < itens.Count; i++)
                        {

                            coluna.Item().Row(linha =>
                            {
                                Item item = itens[i];
                                linha.RelativeItem(1).Text($"{i + 1}").FontSize(7);
                                linha.RelativeItem(3).Text(item.NomeProduto).FontSize(7);
                                linha.RelativeItem().Text(item.quantidade).FontSize(7);
                                linha.RelativeItem().Text(item.preco_real).FontSize(7);

                            });

                        }
                        coluna.Item().LineHorizontal(0.5f);
                        coluna.Item().Row(linha =>
                        {
                            decimal total = itens.Sum(item => item.sub_total);
                            linha.RelativeItem().AlignRight().Text($"Total: {total}").FontSize(7);

                        });

                    });

                    // repete em todas as paginas.
                    pagina.Footer().Column(coluna =>
                    {

                        coluna.Item().LineHorizontal(0.5f);
                        coluna.Item().AlignLeft().Text($"Data: {data:dd/MM//yyyy HH:mm:ss}");
                        coluna.Item().AlignLeft().Text("Compre Mais").Italic();
                        coluna.Item().AlignLeft().Text($"Funcionario: ");
                        coluna.Item().AlignLeft().Text("Todos os Produtos são de providência duvidosa").FontSize(0.10f);


                    });
                });





            });

            return documento;
        }

        public void salvarPdf(Document documento)
        {
            //var dialogo = new SaveFileDialog 
            //{ 
            //    Title = "Salvar Documento",
            // FileName = "nota.pdf",
            // Filter =  "PDF|*.pdf",


            //};
            //if (dialogo.ShowDialog() == DialogResult.OK)
            //{


            //}
            string pasta = Path.GetTempPath();
            string nomeArquivo = $"doc_{Guid.NewGuid().ToString()}.pdf";
            string caminho = Path.Combine(pasta, nomeArquivo);

            documento.GeneratePdf(caminho);

            //abre o documento
            Process.Start(new ProcessStartInfo
            {
                FileName = caminho,
                UseShellExecute = true
            });
        }



        private void resumo(IContainer conteudo, List<Vendas> listadevendas)
        {
            int quantidadeDevendas = listadevendas.Count();
            Vendas? maiorVenda = listadevendas.OrderByDescending(venda => venda.total).FirstOrDefault();
            Vendas? menorVenda = listadevendas.OrderBy(venda => venda.total).FirstOrDefault();
            conteudo.Column(coluna =>
            {
                coluna.Item()
                .Background(Colors.LightBlue.Darken1)
                .Border(0.5f, Colors.LightBlue.Darken2)
                .Padding(8)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("Resumo Geral");

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Maior Venda : {maiorVenda.total:c2}");
                    linha.RelativeItem().Text($"Menor Venda : {menorVenda.total:c2}");
                });
            });
        }


        private void RankFuncionario(IContainer conteudo, List<Vendas> listadevendas)
        {
            var funcionario = listadevendas.GroupBy(venda => new
            {
                venda.id_funcionario,
                nomefuncionario = venda.nome_funcionario
            }).Select(grupo => new
            {
                id_funcionario = grupo.Key.id_funcionario,
                nome = grupo.Key.nomefuncionario,
                quantidadevendas = grupo.Count(),
                total = grupo.Sum(venda => venda.total)
            }).OrderByDescending(funcionario => funcionario.total).ToList();

            conteudo.Column(coluna =>
            {
                coluna.Item()
                .PaddingTop(10)
                .Background(Colors.LightBlue.Darken1)
                .Padding(8)
                .Border(0.5f, Colors.LightBlue.Darken2)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("Funcionario Do Mes");
                coluna.Spacing(10);

                coluna.Item().Table(tabela =>
                {
                    tabela.ColumnsDefinition(coluna =>
                    {
                        coluna.ConstantColumn(30);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn(2);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn();
                    });
                    tabela.Header(cabecalho =>
                    {
                        cabecalho.Cell().Text($"#");
                        cabecalho.Cell().Text($"cod");
                        cabecalho.Cell().Text($"nome");
                        cabecalho.Cell().Text($"QTD");
                        cabecalho.Cell().Text($"Total");

                    });
                    int pos = 1;
                    foreach (var funcionario in funcionario)
                    {
                        tabela.Cell().Text($"{pos}º");
                        tabela.Cell().Text($"{funcionario.id_funcionario}");
                        tabela.Cell().Text($"{funcionario.nome}");
                        tabela.Cell().Text($"{funcionario.quantidadevendas}");
                        tabela.Cell().Text($"{funcionario.total:C2}");
                    }
                });


            });

        }


        private void demonstrativo(IContainer conteudo, List<Vendas> listadevendas)
        {
            decimal totalVendido = listadevendas.Sum(venda => venda.total);
            decimal taxa = 0.04m;
            decimal Imposto = totalVendido * taxa;
            decimal custoMercadoriaVendida = 0.24m;
            decimal custoMercadoria = custoMercadoriaVendida * totalVendido - totalVendido;

            conteudo.Column(coluna =>
            {
                coluna.Item()
                .PaddingTop(10)
                .Background(Colors.LightBlue.Darken1)
                .Padding(8)
                .Border(0.5f, Colors.LightBlue.Darken2)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("Demonstrativo De Vendas");

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"faturamento");
                    linha.RelativeItem().Text($"{totalVendido:c2}").AlignRight().FontSize(16).Bold();
                });

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"imposto {taxa*100}%");
                    linha.RelativeItem().Text($"{Imposto:c2}").AlignRight().FontSize(16).Bold();
                });

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"receita liquida");
                    linha.RelativeItem().Text($"{totalVendido - Imposto:c2}").AlignRight().FontSize(16).Bold();
                });

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Custo de Mercadoria Vendida");
                    linha.RelativeItem().Text($"{custoMercadoria:c2}").AlignRight().FontSize(16).Bold();
                });

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Lucro Bruto");
                    linha.RelativeItem().Text($"{(totalVendido - Imposto) + custoMercadoria:c2}").AlignRight().FontSize(16).Bold();
                });
            });
        }


        private void rankDosProdutos(IContainer conteudo, List<Vendas> listadevendas)
        {
            var produtos = listadevendas.SelectMany(vendas =>
            vendas.itens.Select(item => new
            {
                vendas = vendas,
                item = item
            })
            ).GroupBy(registro => new
            {
                registro.item.cod_prod,
                registro.item.NomeProduto,
                registro.item.marca_produto
            }).Select(grupo => new
            {
                codigo = grupo.Key.cod_prod,
                nome = grupo.Key.NomeProduto,
                marca = grupo.Key.marca_produto,
                quantidade = grupo.Sum(i => i.item.quantidade),
                quantidadeVendas = grupo.Select(v => v.vendas.cod_venda).Distinct().Count(),
                total = grupo.Sum(v => v.item.sub_total)

            });
            conteudo.Column(coluna =>
            {

                coluna.Item()
                .PaddingTop(15)
                .Background(Colors.LightBlue.Darken1)
                .Padding(8)
                .Border(0.5f, Colors.LightBlue.Darken2)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("Funcionario Do Mes");
                coluna.Spacing(10);

                coluna.Item().Table(tabela =>
                {
                    tabela.ColumnsDefinition(coluna =>
                    {
                        coluna.ConstantColumn(30);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn(2);
                        coluna.RelativeColumn(2);
                        coluna.ConstantColumn(40);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn();
                    });
                    tabela.Header(cabecalho =>
                    {
                        cabecalho.Cell().Background(Colors.LightGreen.Lighten1).BorderBottom(0.5f).Text($"#");
                        cabecalho.Cell().Background(Colors.LightGreen.Lighten1).BorderBottom(0.5f).Text($"cod");
                        cabecalho.Cell().Background(Colors.LightGreen.Lighten1).BorderBottom(0.5f).Text($"nome");
                        cabecalho.Cell().Background(Colors.LightGreen.Lighten1).BorderBottom(0.5f).Text($"marca");
                        cabecalho.Cell().Background(Colors.LightGreen.Lighten1).BorderBottom(0.5f).Text($"QTD");
                        cabecalho.Cell().Background(Colors.LightGreen.Lighten1).BorderBottom(0.5f).Text($"vendas");
                        cabecalho.Cell().Background(Colors.LightGreen.Lighten1).BorderBottom(0.5f).Text($"Total");

                    });
                    int pos = 1;
                    foreach (var produto in produtos)
                    {
                        tabela.Cell().Text($"{pos}º");
                        tabela.Cell().Text($"{produto.codigo}");
                        tabela.Cell().Text($"{produto.nome}");
                        tabela.Cell().Text($"{produto.marca}");
                        tabela.Cell().Text($"{produto.quantidade}");
                        tabela.Cell().Text($"{produto.quantidadeVendas}");
                        tabela.Cell().Text($"{produto.total:C2}").AlignRight();
                    }

                });
            });
        }


        public Document gerarRelatorioMensal(List<Vendas> listadevendas)
        {
            DateTime data = DateTime.Now;
            int quantidadedevendas = listadevendas.Count();
            DateTime dataInicial = (quantidadedevendas < 1) ? data : listadevendas.Min(venda => venda.data);
            DateTime dataFinal = (quantidadedevendas < 1) ? data : listadevendas.Max(venda => venda.data);

            var documento = Document.Create(conteudo =>
            {
                conteudo.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4);
                    pagina.Margin(10);
                    pagina.DefaultTextStyle(estilo => estilo.FontSize(12));

                    //cabeçalho
                    pagina.Header().Column(coluna =>
                    {
                        coluna.Item().Text("Relatório Mensal").AlignCenter().FontSize(18);
                        coluna.Item().Text("Panteão store");
                        coluna.Item().Text($"Periodo: {dataInicial:dd/MM/yyyy} a {dataFinal:dd/MM/yyyy}");
                        coluna.Item().LineHorizontal(1f);
                    });

                    //conteudo principal
                    pagina.Content().Column(coluna =>
                    {
                        if (quantidadedevendas < 1)
                        {
                            coluna.Item().Text("Não há vendas para gerar o relatório.");
                            return;
                        }
                        coluna.Item().Element(conteudo => resumo(conteudo, listadevendas));
                        coluna.Item().Element(conteudo => RankFuncionario(conteudo, listadevendas));
                        coluna.Item().Element(conteudo => rankDosProdutos(conteudo, listadevendas));
                        coluna.Item().Element(conteudo => demonstrativo(conteudo, listadevendas));
                    });

                    // rodapé
                    pagina.Footer().Column(coluna =>
                    {
                        coluna.Item().LineHorizontal(1f); coluna.Item().Row(linha =>
                        {
                            linha.RelativeItem().Text($"{data:dd:MM:yyyy HH:mm:ss}");
                            linha.RelativeItem().AlignRight().Text(texto =>
                            {
                                texto.Span("Pagina ");
                                texto.CurrentPageNumber();
                                texto.Span(" de ");
                                texto.TotalPages();
                            });
                        });

                    });


                });

            });
            return documento;
        }



    }
}

