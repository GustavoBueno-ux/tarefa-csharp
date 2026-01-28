public class Tarefa
{
    public int Id = 1;
    public string Nome;
    public bool Concluida;

    public string Status
    {
        get
        {
            return Concluida ? "Concluída" : "Pendente";
        }
    }
    
    public Tarefa(int id, string nome, bool concluida)
    {
        Id = id;
        Nome = nome;
        Concluida = concluida;
    }
}