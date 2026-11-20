using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizzaria
{
    internal class Acompanhamentos : Produto
    {
        public Acompanhamentos(string nome, double valor, string descricao)
            : base(nome, valor, descricao)
        {
        }

        public override void ExibirInformacoes()
        {
            Console.WriteLine("----- ACOMPANHAMENTO -----");
            base.ExibirInformacoes();
        }
    }
}