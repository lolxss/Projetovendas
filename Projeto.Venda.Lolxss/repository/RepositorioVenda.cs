using MySqlConnector;
using Projeto.Venda.Lolxss.Controle;
using Projeto.Venda.Lolxss.database;
using Projeto.Venda.Lolxss.model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projeto.Venda.Lolxss.repository
{
    internal class RepositorioVenda
    {

        public bool cadastrarVenda(Vendas venda)
        {
            using MySqlConnection conexao = BancoDeDados.Conexao();
            using MySqlTransaction transacao = conexao.BeginTransaction();
            try
            {
                //bloquear os produtos
                foreach (var item in venda.itens)
                {
                    string sqlblock = @"SELECT * FROM produtos
                        WHERE cod_prod = @cod_prod FOR UPDATE";
                    using var cmdblock = new MySqlCommand(sqlblock, conexao, transacao);
                    cmdblock.Parameters.AddWithValue("@cod_prod", item.cod_prod);
                    using var cursor = cmdblock.ExecuteReader();
                    if (!cursor.Read())
                    {
                        throw new Exception("produto erro no registro");
                    }
                
                
                }

                //registrar a Vendas

                string sqlregistrador = @"INSERT INTO venda(id_funcionario) VALUES (@id_funcionario)";
                using var cmdvenda = new MySqlCommand(sqlregistrador, conexao, transacao);
                cmdvenda.Parameters.AddWithValue("@cod_prod", venda.id_funcionario);
                cmdvenda.ExecuteNonQuery();
                venda.cod_venda = (int)cmdvenda.LastInsertedId;
                //using var cursor = cmd.ExecuteReader();

                //resgistrar os itens
                foreach (Item  item in venda.itens)

                //atualizar a quantidade de itens do produto



                transacao.Commit();
                return true;
            }
            catch (Exception ex)
            { 
              transacao.Rollback();

                throw ex;
            
            };
        }

        public List<Vendas> listarVendas(int mes, int ano)
        {
            DateTime dataInicial = new DateTime(ano, mes, 1);
            DateTime dataFinal = dataInicial.AddMonths(1);

            string sql = @"SELECT 
                venda.*,
                funcionario.nome AS nome_funcionario,
                itens.*,
                produtos.nome, produtos.marca
            FROM venda
            JOIN funcionario
	            ON funcionario.id_funcionario = venda.id_funcionario
            JOIN itens
	            ON itens.cod_venda = venda.cod_venda
            JOIN produtos
	            ON produtos.cod_prod = itens.cod_prod
            WHERE venda.data >= @dataInicial AND venda.data < @dataFinal
            ORDER BY venda.data, venda.cod_venda, produtos.cod_prod;";


            using MySqlConnection conexao = BancoDeDados.Conexao();
            using MySqlCommand comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@dataInicial", dataInicial);
            comando.Parameters.AddWithValue("@dataFinal", dataFinal);


            MySqlDataReader cursor = comando.ExecuteReader();
            List<Vendas> listadevendas = new List<Vendas>();
            while(cursor.Read())
            {
                int cod_venda = cursor.GetInt32("cod_venda");
                Vendas? venda = listadevendas.Find(v => v.cod_venda == cod_venda);
                if(venda == null)
                {
                    venda = new Vendas
                    {
                        cod_venda = cursor.GetInt32("cod_venda"),
                        id_funcionario = cursor.GetInt32("id_funcionario"),
                        data = cursor.GetDateTime("data"),
                        nome_funcionario = cursor.GetString("nome_funcionario")
                    };
                    listadevendas.Add(venda);
                }
                if (!cursor.IsDBNull(cursor.GetOrdinal("cod_itens")))
                {
                    Item item = new Item
                    {
                        cod_itens = cursor.GetInt32("cod_itens"),
                        cod_venda = cod_venda,
                        cod_prod = cursor.GetInt32("cod_prod"),
                        quantidade = cursor.GetInt32("quantidade"),
                        preco = cursor.GetInt32("preco"),
                        NomeProduto = cursor.GetString("nome"),
                        marca_produto = cursor.GetString("marca"),
                    };
                    venda.itens.Add(item);
                }
               
            }
            return listadevendas;
        }

        
    }
}
