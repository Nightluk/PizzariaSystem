
using Pizzaria;
using System;
using System.Collections.Generic;

int opcao = 0;

List<Produto> produtos = new List<Produto>();
List<Produto> carrinho = new List<Produto>();

// PRODUTOS BASE

produtos.Add(new Pizzas("Calabresa", 40.00, "Mussarela, calabresa e cebola"));
produtos.Add(new Pizzas("Mussarela", 38.00, "Mussarela, tomate e oregano"));
produtos.Add(new Pizzas("Frango com Catupiry", 45.00, "Frango desfiado e catupiry"));
produtos.Add(new Pizzas("Portuguesa", 48.00, "Presunto, ovos, cebola e mussarela"));

produtos.Add(new Acompanhamentos("Coca-Cola 2L", 12.00, "Refrigerante de 2 litros"));
produtos.Add(new Acompanhamentos("Batata Frita", 18.00, "Porção de batatas fritas"));
produtos.Add(new Acompanhamentos("Guarana 2L", 10.00, "Refrigerante de 2 litros"));

// MENU PRINCIPAL'

do
{
    Console.Clear();

    Console.WriteLine("---------------- PIZZARIA ---------------\n\n");
    Console.WriteLine("0 - Iniciar venda");
    Console.WriteLine("1 - Registrar Pizzas");
    Console.WriteLine("2 - Registrar Acompanhamentos");
    Console.WriteLine("3 - Listar produtos");
    Console.WriteLine("4 - Sair");

    Console.Write("\nEscolha uma opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 0:

            Console.Clear();

            Console.WriteLine("---------- INICIAR VENDA ----------\n");

            carrinho.Clear();

            AdicionarProdutos(produtos, carrinho, true);

            Console.Write("\nDeseja adicionar acompanhamentos? (S/N): ");
            string resposta = Console.ReadLine().ToUpper();

            if (resposta == "S")
            {
                AdicionarProdutos(produtos, carrinho, false);
            }

            Console.Clear();

            Console.WriteLine("---------- RESUMO DA VENDA ----------\n");

            double total = 0;

            foreach (Produto produto in carrinho)
            {
                produto.ExibirInformacoes();
                Console.WriteLine("------------------------------");

                total += produto.Valor;
            }

            Console.WriteLine("\nTOTAL: R$ " + total.ToString("F2"));

            Console.WriteLine("\n1 - Finalizar venda");
            Console.WriteLine("2 - Cancelar venda");

            Console.Write("\nEscolha: ");
            int finalizar = int.Parse(Console.ReadLine());

            if (finalizar == 1)
            {
                Console.WriteLine("\nVenda finalizada com sucesso!");
            }
            else
            {
                carrinho.Clear();
                Console.WriteLine("\nVenda cancelada!");
            }

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

            break;

        case 1:

            Console.Clear();

            Console.WriteLine("---------- REGISTRAR PIZZA ----------\n");

            Console.Write("Digite o nome da pizza: ");
            string nomePizza = Console.ReadLine();

            Console.Write("Digite o valor da pizza: ");
            double valorPizza = double.Parse(Console.ReadLine());

            Console.Write("Digite uma pequena descrição da pizza: ");
            string descricaoPizza = Console.ReadLine();

            Pizzas novaPizza = new Pizzas(nomePizza, valorPizza, descricaoPizza);

            produtos.Add(novaPizza);

            Console.WriteLine("\nPizza cadastrada com sucesso!");

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

            break;

        case 2:

            Console.Clear();

            Console.WriteLine("---------- REGISTRAR ACOMPANHAMENTO ----------\n");

            Console.Write("Digite o nome do acompanhamento: ");
            string nomeAcompanhamento = Console.ReadLine();

            Console.Write("Digite o valor do acompanhamento: ");
            double valorAcompanhamento = double.Parse(Console.ReadLine());

            Console.Write("Digite uma pequena descrição do acompanhamento: ");
            string descricaoAcompanhamento = Console.ReadLine();

            Acompanhamentos novoAcompanhamento = new Acompanhamentos(nomeAcompanhamento, valorAcompanhamento, descricaoAcompanhamento);

            produtos.Add(novoAcompanhamento);

            Console.WriteLine("\nAcompanhamento cadastrado com sucesso!");

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

            break;

        case 3:

            Console.Clear();

            Console.WriteLine("---------- PRODUTOS CADASTRADOS ----------\n");

            if (produtos.Count == 0)
            {
                Console.WriteLine("Nenhum produto cadastrado!");
            }
            else
            {
                foreach (Produto produto in produtos)
                {
                    produto.ExibirInformacoes();
                    Console.WriteLine("------------------------------");
                }
            }

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

            break;

        case 4:

            Console.Clear();

            Console.WriteLine("Encerrando o sistema...");

            break;

        default:

            Console.Clear();

            Console.WriteLine("Opção inválida!");

            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();

            break;
    }

} while (opcao != 4);


// MÉTODO PARA ADICIONAR PRODUTOS AO CARRINHO

void AdicionarProdutos(List<Produto> produtos, List<Produto> carrinho, bool pizza)
{
    string resposta = "S";

    while (resposta == "S")
    {
        Console.Clear();

        if (pizza)
        {
            Console.WriteLine("---------- ESCOLHA UMA PIZZA ----------\n");
        }
        else
        {
            Console.WriteLine("---------- ESCOLHA UM ACOMPANHAMENTO ----------\n");
        }

        List<Produto> disponiveis = new List<Produto>();

        foreach (Produto produto in produtos)
        {
            if (pizza && produto is Pizzas)
            {
                disponiveis.Add(produto);
            }
            else if (!pizza && produto is Acompanhamentos)
            {
                disponiveis.Add(produto);
            }
        }

        if (disponiveis.Count == 0)
        {
            Console.WriteLine("Nenhum produto disponível!");
            return;
        }

        for (int i = 0; i < disponiveis.Count; i++)
        {
            Console.WriteLine(i + " - " + disponiveis[i].Nome + " | R$ " + disponiveis[i].Valor.ToString("F2"));
        }

        Console.Write("\nEscolha um produto: ");
        int escolha = int.Parse(Console.ReadLine());

        if (escolha >= 0 && escolha < disponiveis.Count)
        {
            carrinho.Add(disponiveis[escolha]);

            Console.WriteLine("\nProduto adicionado ao carrinho!");
        }
        else
        {
            Console.WriteLine("\nOpção inválida!");
        }

        Console.Write("\nDeseja adicionar outro produto? (S/N): ");
        resposta = Console.ReadLine().ToUpper();
    }
}
