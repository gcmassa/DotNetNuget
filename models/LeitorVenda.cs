using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json; //declara para poder usar classe JsonProperty

namespace DotNetNuget.models
{
    public class LeitorVenda
    {
        public LeitorVenda(int id, string produto, decimal preco, DateTime datavenda)
        {
            Id = id;
            Produto = produto;
            Preco = preco;
            DataVenda = datavenda;
        }
        public int Id { get; set; }
        [JsonProperty("Nome_Produto")] //Caso haja uma mudanca no descritivo do arquivo Json, para nao conflitar com a convensao do C#
        public string Produto { get; set; }
        public decimal Preco { get; set; }
        public DateTime DataVenda { get; set; }
    }
}