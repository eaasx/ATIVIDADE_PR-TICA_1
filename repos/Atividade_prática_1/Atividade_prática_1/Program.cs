using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<string> nomes = new List<string>();
    static List<string> grupos = new List<string>();
    static List<double> cargas = new List<double>();
    static List<int> repeticoes = new List<int>();

    static void Main(string[] args)
    {
        int opcao;

        do
        {
            ExibirMenu();
            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida! Digite um número de 0 a 7.");
                continue;
            }

            Console.Clear();
            switch (opcao)
            {
                case 1: AdicionarExercicio(); break;
                case 2: ListarExercicios(); break;
                case 3: BuscarPorNome(); break;
                case 4: FiltrarPorGrupo(); break;
                case 5: CalcularCargaTotal(); break;
                case 6: ExibirMaisPesado(); break;
                case 7: RemoverExercicio(); break;
                case 0: Console.WriteLine("Saindo do sistema..."); break;
                default: Console.WriteLine("Opção inexistente!"); break;
            }

            if (opcao != 0)
            {
                Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
                Console.Clear();
            }

        } while (opcao != 0);
    }

    static void ExibirMenu()
    {
        Console.WriteLine("=== SISTEMA DE TREINO ACADEMIA ===");
        Console.WriteLine("1 - Adicionar exercício");
        Console.WriteLine("2 - Listar exercícios");
        Console.WriteLine("3 - Buscar exercício por nome");
        Console.WriteLine("4 - Filtrar por grupo muscular");
        Console.WriteLine("5 - Calcular carga total do treino");
        Console.WriteLine("6 - Exibir exercício mais pesado");
        Console.WriteLine("7 - Remover exercício");
        Console.WriteLine("0 - Sair");
        Console.Write("Escolha uma opção: ");
    }

 
    static void AdicionarExercicio()
    {
        string nome, grupo;
        double carga;
        int reps;

        do
        {
            Console.Write("Nome do exercício: ");
            nome = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(nome));

       
        do
        {
            Console.Write("Grupo muscular: ");
            grupo = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(grupo));

        
        while (true)
        {
            Console.Write("Carga (kg): ");
            if (double.TryParse(Console.ReadLine(), out carga) && carga >= 0) break;
            Console.WriteLine("Carga inválida! Digite um valor numérico >= 0.");
        }

        
        while (true)
        {
            Console.Write("Repetições: ");
            if (int.TryParse(Console.ReadLine(), out reps) && reps >= 1) break;
            Console.WriteLine("Repetições inválidas! Digite um valor inteiro >= 1.");
        }

        nomes.Add(nome);
        grupos.Add(grupo);
        cargas.Add(carga);
        repeticoes.Add(reps);

        Console.WriteLine("\nExercício adicionado com sucesso!");
    }

   
    static void ListarExercicios()
    {
        if (ListaVazia()) return;

        Console.WriteLine("LISTA DE EXERCÍCIOS:");
        for (int i = 0; i < nomes.Count; i++)
        {
            Console.WriteLine($"{nomes[i]} - {grupos[i]} - {cargas[i]}kg - {repeticoes[i]} reps");
        }
    }

    static void BuscarPorNome()
    {
        if (ListaVazia()) return;

        Console.Write("Digite o nome do exercício para buscar: ");
        string busca = Console.ReadLine();

       
        int index = nomes.FindIndex(n => n.Equals(busca, StringComparison.OrdinalIgnoreCase));

        if (index != -1)
        {
            Console.WriteLine("\nExercício Encontrado:");
            Console.WriteLine($"{nomes[index]} | Grupo: {grupos[index]} | Carga: {cargas[index]}kg | Reps: {repeticoes[index]}");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }

    
    static void FiltrarPorGrupo()
    {
        if (ListaVazia()) return;

        Console.Write("Digite o grupo muscular: ");
        string filtro = Console.ReadLine();

   
        var filtrados = nomes.Where((n, index) => grupos[index].Equals(filtro, StringComparison.OrdinalIgnoreCase)).ToList();

        if (filtrados.Any())
        {
            Console.WriteLine($"\nExercícios de {filtro}:");
            filtrados.ForEach(n => Console.WriteLine($"- {n}"));
        }
        else
        {
            Console.WriteLine("Nenhum exercício encontrado para este grupo.");
        }
    }


    static void CalcularCargaTotal()
    {
        if (ListaVazia()) return;

        double total = cargas.Sum(); 
        Console.WriteLine($"A carga total do treino é: {total} kg");
    }


    static void ExibirMaisPesado()
    {
        if (ListaVazia()) return;

        double maiorCarga = cargas.Max(); 
        int index = cargas.IndexOf(maiorCarga);

        Console.WriteLine($"O exercício mais pesado é: {nomes[index]} com {cargas[index]} kg.");
    }


    static void RemoverExercicio()
    {
        if (ListaVazia()) return;

        Console.Write("Digite o nome do exercício a ser removido: ");
        string busca = Console.ReadLine();

        int index = nomes.FindIndex(n => n.Equals(busca, StringComparison.OrdinalIgnoreCase));

        if (index != -1)
        {
            nomes.RemoveAt(index);
            grupos.RemoveAt(index);
            cargas.RemoveAt(index);
            repeticoes.RemoveAt(index);
            Console.WriteLine("Exercício removido com sucesso!");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }

    static bool ListaVazia()
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado no momento.");
            return true;
        }
        return false;
    }
}