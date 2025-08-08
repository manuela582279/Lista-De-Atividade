internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("**********Atividade01**********");
        List<string> tarefas = new List<string>();
        tarefas.Add("Estudar");
        tarefas.Add("Ler um livro");
        tarefas.Add("Lavar a louça");
        tarefas.Add("Fazer o almoço");
        tarefas.Add("Passar pano");

        tarefas.Insert(2, "Lavar o banheiro");
        tarefas[4] = "Fazer o jantar";
        bool achou = tarefas.Contains("Lavar o banheiro");
        if (achou)
            Console.WriteLine("\nA tarefa existe");
        else
            Console.WriteLine("\nA tarefa não existe");
        tarefas.Remove("Fazer o almoço");
        foreach (string item in tarefas)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("**********Atividade02**********");

        Dictionary<string, string> agenda = new Dictionary<string, string>();


        agenda.Add("Marcela", "9979-1221");
        agenda.Add("Lucas", "8238-272");
        agenda.Add("Ana", "7217-3693");
        agenda.Add("Carlos", "6116-4874");
        agenda.Add("Paula", "7115-5005");

        agenda["Lucas"] = "00340-0900";


        if (agenda.ContainsKey("Marcela"))
        {
            Console.WriteLine($"\nO contato 'Maria' existe na agenda. Telefone: {agenda["Marcela"]}");
        }
        else
        {
            Console.WriteLine("\nO contato 'Maria' não foi encontrado na agenda.");
        }


        agenda.Remove("Ana");


        Console.WriteLine("\nContatos restantes na agenda:");
        foreach (KeyValuePair<string, string> item in agenda)
        {
            Console.WriteLine($"Nome: {item.Key}, Telefone: {item.Value}");
        }


        Console.WriteLine("\nContatos restantes na agenda (usando var):");
        foreach (var item in agenda)
        {
            Console.WriteLine($"Nome: {item.Key}, Telefone: {item.Value}");
        }

        Console.WriteLine("************* Atividade 03 *************");

        Queue<string> fila = new Queue<string>();


        fila.Enqueue("Ana");
        fila.Enqueue("Lucas");
        fila.Enqueue("Ana");
        fila.Enqueue("Carlos");
        fila.Enqueue("Paula");


        Console.WriteLine("\nClientes na fila:");
        foreach (var pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }


        string primeiroFila = fila.Dequeue();
        Console.WriteLine($"\n{primeiroFila} foi o primeiro e saiu da fila.");

        int posicao = 1;
        bool encontrou = false;
        foreach (var pessoa in fila)
        {
            if (pessoa == "Lucas")
            {
                Console.WriteLine($"\nLucas ainda está na fila. Posição: {posicao}");
                encontrou = true;
                break;
            }
            posicao++;
        }
        if (!encontrou)
        {
            Console.WriteLine("\nLucas não está mais na fila.");
        }


        string segundoFila = fila.Dequeue();
        Console.WriteLine($"\n{segundoFila} também saiu da fila.");


        Console.WriteLine("\nClientes restantes na fila:");
        foreach (var pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }

        Console.WriteLine("************* Atividade 04 *************");


        Stack<string> historico = new Stack<string>();


        historico.Push("https://google.com");
        historico.Push("https://senai.br");
        historico.Push("https://microsoft.com");
        historico.Push("https://github.com");
        historico.Push("https://openai.com");


        Console.WriteLine("\nPáginas no histórico:");
        foreach (var pagina in historico)
        {
            Console.WriteLine(pagina);
        }


        string ultimaPagina = historico.Pop();
        Console.WriteLine($"\nA última página visitada que saiu do histórico foi: {ultimaPagina}");


        if (historico.Contains("https://senai.br"))
        {
            Console.WriteLine("\nA página https://senai.br está no histórico.");
        }
        else
        {
            Console.WriteLine("\nA página https://senai.br não está no histórico.");
        }


        string segundaPagina = historico.Pop();
        Console.WriteLine($"\nOutra página que saiu do histórico foi: {segundaPagina}");


        Console.WriteLine("\nPáginas restantes no histórico:");
        foreach (var pagina in historico)
        {
            Console.WriteLine(pagina);
        }
    }
}


