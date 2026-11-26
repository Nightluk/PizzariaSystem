using System;
using System.Collections.Generic;
using System.Globalization;
using Pizzaria;

int opcao = 0;

List<Produto> produtos = new List<Produto>
{
    new Pizzas("Calabresa", 40.00, "Mussarela, calabresa e cebola"),
    new Pizzas("Mussarela", 38.00, "Mussarela, tomate e oregano"),
    new Pizzas("Frango com Catupiry", 45.00, "Frango desfiado e catupiry"),
    new Pizzas("Portuguesa", 48.00, "Presunto, ovos, cebola e mussarela"),
    new Acompanhamentos("Coca-Cola 2L", 12.00, "Refrigerante de 2 litros"),
    new Acompanhamentos("Batata Frita", 18.00, "Porção de batatas fritas"),
    new Acompanhamentos("Guarana 2L", 10.00, "Refrigerante de 2 litros")
};

List<Produto> carrinho = new List<Produto>();

do
{
    Console.Clear();
    Console.WriteLine("---------------- PIZZARIA ---------------\n");
    Console.WriteLine("0 - Iniciar venda");
    Console.WriteLine("1 - Registrar Pizzas");
    Console.WriteLine("2 - Registrar Acompanhamentos");
    Console.WriteLine("3 - Listar produtos");
    Console.WriteLine("4 - Sair");

    opcao = LerInteiro("\nEscolha uma opção: ");

    switch (opcao)
    {
        case 0:
            carrinho.Clear();

            AdicionarProdutos(produtos, carrinho, isPizza: true);

            if (LerSimNao("\nDeseja adicionar acompanhamentos? (S/N): ") == "S")
            {
                AdicionarProdutos(produtos, carrinho, isPizza: false);
            }

            bool decidirPedido = true;

            while (decidirPedido)
            {
                Console.Clear();
                Console.WriteLine("---------- RESUMO DO PEDIDO ----------\n");

                if (carrinho.Count == 0)
                {
                    Console.WriteLine("O carrinho está vazio.");
                    Console.WriteLine("\n1 - Adicionar produtos");
                    Console.WriteLine("2 - Cancelar venda");

                    int escolhaVazio = LerInteiro("\nEscolha: ");
                    if (escolhaVazio == 1)
                    {
                        AdicionarProdutos(produtos, carrinho, isPizza: true);
                        if (LerSimNao("\nDeseja adicionar acompanhamentos? (S/N): ") == "S")
                        {
                            AdicionarProdutos(produtos, carrinho, isPizza: false);
                        }
                        continue;
                    }

                    Console.WriteLine("\nVenda cancelada!");
                    Pausar();
                    decidirPedido = false;
                    break;
                }

                double total = 0;
                for (int i = 0; i < carrinho.Count; i++)
                {
                    Console.Write($"[{i}] ");
                    carrinho[i].ExibirInformacoes();
                    Console.WriteLine("------------------------------");
                    total += carrinho[i].Valor;
                }

                Console.WriteLine($"\nTOTAL: R$ {total:F2}");
                Console.WriteLine("\n1 - Finalizar venda");
                Console.WriteLine("2 - Remover item do pedido");
                Console.WriteLine("3 - Adicionar mais itens");
                Console.WriteLine("4 - Cancelar venda");

                int acao = LerInteiro("\nEscolha uma opção: ");

                switch (acao)
                {
                    case 1:
                        Console.WriteLine("\nVenda finalizada com sucesso!");
                        Pausar();
                        decidirPedido = false;
                        break;

                    case 2:
                        int indiceRemover = LerInteiro("Digite o número [indice] do item para remover: ");
                        if (indiceRemover >= 0 && indiceRemover < carrinho.Count)
                        {
                            Produto removido = carrinho[indiceRemover];
                            carrinho.RemoveAt(indiceRemover);
                            Console.WriteLine($"\n\"{removido.Nome}\" removido do pedido.");
                        }
                        else
                        {
                            Console.WriteLine("\nÍndice inválido!");
                        }
                        Pausar();
                        break;

                    case 3:
                        string tipoAdd = LerSimNao("Adicionar (S) Pizza ou (N) Acompanhamento? (S/N): ");
                        AdicionarProdutos(produtos, carrinho, isPizza: tipoAdd == "S");
                        break;

                    case 4:
                        carrinho.Clear();
                        Console.WriteLine("\nVenda cancelada!");
                        Pausar();
                        decidirPedido = false;
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida!");
                        Pausar();
                        break;
                }
            }

            break;

        case 1:
            CadastrarProduto(produtos, isPizza: true);
            break;

        case 2:
            CadastrarProduto(produtos, isPizza: false);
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

            Pausar();
            break;

        case 4:
            Console.Clear();
            Console.WriteLine("Encerrando o sistema...");
            break;

        default:
            Console.Clear();
            Console.WriteLine("Opção inválida!");
            Pausar();
            break;
    }

} while (opcao != 4);

void CadastrarProduto(List<Produto> listaProdutos, bool isPizza)
{
    Console.Clear();
    string tipo = isPizza ? "PIZZA" : "ACOMPANHAMENTO";
    Console.WriteLine($"---------- REGISTRAR {tipo} ----------\n");

    Console.Write($"Digite o nome do(a) {tipo.ToLower()}: ");
    string nome = (Console.ReadLine() ?? "").Trim();

    double valor = LerDouble($"Digite o valor do(a) {tipo.ToLower()}: ");

    Console.Write($"Digite uma pequena descrição do(a) {tipo.ToLower()}: ");
    string descricao = (Console.ReadLine() ?? "").Trim();

    Produto novoProduto = isPizza
        ? new Pizzas(nome, valor, descricao)
        : new Acompanhamentos(nome, valor, descricao);

    listaProdutos.Add(novoProduto);
    Console.WriteLine($"\n{char.ToUpper(tipo[0]) + tipo.Substring(1).ToLower()} cadastrado(a) com sucesso!");
    Pausar();
}

void AdicionarProdutos(List<Produto> listaProdutos, List<Produto> listaCarrinho, bool isPizza)
{
    string resposta = "S";

    while (resposta == "S")
    {
        Console.Clear();
        Console.WriteLine(isPizza
            ? "---------- ESCOLHA UMA PIZZA ----------\n"
            : "---------- ESCOLHA UM ACOMPANHAMENTO ----------\n");

        List<Produto> disponiveis = new List<Produto>();

        foreach (Produto produto in listaProdutos)
        {
            if ((isPizza && produto is Pizzas) || (!isPizza && produto is Acompanhamentos))
            {
                disponiveis.Add(produto);
            }
        }

        if (disponiveis.Count == 0)
        {
            Console.WriteLine("Nenhum produto disponível!");
            Pausar();
            return;
        }

        for (int i = 0; i < disponiveis.Count; i++)
        {
            Console.WriteLine($"{i} - {disponiveis[i].Nome} | R$ {disponiveis[i].Valor:F2}");
        }

        int escolha = LerInteiro("\nEscolha um produto: ");

        if (escolha >= 0 && escolha < disponiveis.Count)
        {
            listaCarrinho.Add(disponiveis[escolha]);
            Console.WriteLine("\nProduto adicionado ao carrinho!");
        }
        else
        {
            Console.WriteLine("\nOpção inválida!");
        }

        resposta = LerSimNao("\nDeseja adicionar outro produto? (S/N): ");
    }
}

int LerInteiro(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        string entrada = (Console.ReadLine() ?? "").Trim();
        if (int.TryParse(entrada, out int valor))
        {
            return valor;
        }
        Console.WriteLine("Digite um número inteiro válido.");
    }
}

double LerDouble(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
        if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor) && valor >= 0)
        {
            return valor;
        }
        Console.WriteLine("Digite um valor numérico válido (ex.: 42.50 ou 42,50).");
    }
}

string LerSimNao(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        string entrada = (Console.ReadLine() ?? "").Trim().ToUpper();
        if (entrada == "S" || entrada == "N")
        {
            return entrada;
        }
        Console.WriteLine("Digite apenas S ou N.");
    }
}

void Pausar()
{
    Console.WriteLine("\nPressione ENTER para continuar...");
    Console.ReadLine();
}
