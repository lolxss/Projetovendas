using System;
using System.Collections.Generic;
using System.Text;

namespace Projeto.Venda.Lolxss.model
{
    internal class Vendas
    {
        public int cod_venda {  get; set; }
        public int id_funcionario { get; set; }
        public DateTime data {  get; set; }
        public List<Item> itens {  get; set; } = new List<Item>();

        public  decimal  total => itens.Sum(i => i.sub_total);
        public string nome_funcionario { get; set; }


    }
}
