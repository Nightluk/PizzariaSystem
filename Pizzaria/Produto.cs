using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizzaria
{
    internal class Produto
    {
        public string Nome { get; set; }
        public double Valor { get; set; }
        public string Descricao { get; set; }

        public Produto(string nome, double valor, string descricao)
        {
            Nome = nome;
            Valor = valor;
            Descricao = descricao;
        }

        public virtual void ExibirInformacoes()
        {
            Console.WriteLine("Nome: " + Nome);
            Console.WriteLine("Valor: R$ " + Valor);
            Console.WriteLine("Descrição: " + Descricao);
        }
    }
}