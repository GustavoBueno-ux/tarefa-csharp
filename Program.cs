List<Tarefa> tarefas = new List<Tarefa>();
int proximoId = 1;

bool OpcoesMenu()
{
    Console.Clear();

    Console.WriteLine("\n1 - Adicionar tarefa");
    Console.WriteLine("2 - Listar tarefas");
    Console.WriteLine("3 - Marcar tarefa como concluída");
    Console.WriteLine("4 - Remover tarefa");
    Console.WriteLine("0 - Sair");

    Console.Write("\nDigite sua opção: ");
    string escolha = Console.ReadLine()!;
    int escolhaInt = int.Parse(escolha);

    switch (escolhaInt)
    {
        case 0:
            return false;

        case 1:
            AdicionarTarefa();
            break;

        case 2:
            ExibirTarefas();
            break;

        case 3:
            TarefaConcluida();
            break;

        case 4:
            RemoverTarefa();
            break;

        default:
            Console.WriteLine("Opção inválida!");
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
            break;
    }

    return true;
}

void AdicionarTarefa()
{
    Console.Clear();
    Console.Write("Digite o nome da tarefa para adicionar: ");
    string novaTarefa = Console.ReadLine()!;

    Tarefa tarefa = new Tarefa(proximoId, novaTarefa, false);
    proximoId++;
    tarefas.Add(tarefa);

    Console.WriteLine("\nTarefa adicionada com sucesso!");
    Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey();
}

void ExibirTarefas()
{
    Console.Clear();
    if (tarefas.Count == 0)
    {
        Console.WriteLine("Nenhuma tarefa registrada!");
    }
    else
    {
        foreach (Tarefa t in tarefas)
        {
            Console.WriteLine($"[{t.Id}] {t.Nome} - {t.Status}");
        }
    }
    
    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
    Console.ReadKey();
}

void TarefaConcluida()
{
    Console.Clear();
    if (tarefas.Count == 0)
    {
        Console.WriteLine("Nenhuma tarefa registrada!");
    }
    else
    {
        foreach (Tarefa t in tarefas)
        {
            Console.WriteLine($"[{t.Id}] {t.Nome} - {t.Status}");
        }
    }

    Console.WriteLine("\nDigite o id da tarefa para marcar como concluída: ");
    int id = int.Parse(Console.ReadLine()!);

    Tarefa? tarefaEncontrada = null;

    foreach (Tarefa t in tarefas)
    {
        if (t.Id == id)
        {
            tarefaEncontrada = t;
            break;
        }
    }

    if (tarefaEncontrada != null)
    {
        tarefaEncontrada.Concluida = true;
        Console.WriteLine("Tarefa marcada como concluída!");
    }
    else
    {
        Console.WriteLine("Id não encontrado.");
    }

    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
    Console.ReadKey();
}

void RemoverTarefa()
{
    Console.Clear();
    if (tarefas.Count == 0)
    {
        Console.WriteLine("Nenhuma tarefa registrada!");
    }
    else
    {
        foreach (Tarefa t in tarefas)
        {
            Console.WriteLine($"[{t.Id}] {t.Nome} - {t.Status}");
        }
    }
    Console.WriteLine("\nDigite o id da tarefa para remover: ");
    int id = int.Parse(Console.ReadLine()!);

    Tarefa? tarefaEncontrada = null;

    foreach (Tarefa t in tarefas)
    {
        if (t.Id == id)
        {
            tarefaEncontrada = t;
            break;
        }
    }

    if (tarefaEncontrada != null)
    {
        tarefas.Remove(tarefaEncontrada);
        Console.WriteLine("Tarefa excluída com sucesso!");
    }
    else
    {
        Console.WriteLine("Id não encontrado.");
    }

    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
    Console.ReadKey();
}

while (OpcoesMenu())
{
}
