namespace Aula07.Classes;

public class Filme : Conteudo
{
    private int DuracaoMinutos;

    public Filme(string titulo, string categoria, int anoLancamento, int duracaoMinutos) : base(titulo, categoria, anoLancamento)
    {
        if(duracaoMinutos < 0)
        {
            throw new Exception("Um filme não ter duracao negativa.");
        }

        DuracaoMinutos = duracaoMinutos;
    }
    
    public override void ExibirInformacoes()
    {
        Console.WriteLine($"     ===== FILME =====");
        Console.WriteLine("");
        Console.WriteLine($" Titulo: {GetTitulo()}");
        Console.WriteLine($" Categoria: {GetCategoria()}");
        Console.WriteLine($" Ano: {GetAnoLancamento()}");
        Console.WriteLine($" Duração: {DuracaoMinutos} minutos");
        Console.WriteLine("");
        Console.WriteLine("Filme disponível para assistir.");
        Console.WriteLine("```");
        Console.ReadLine(); 
    }
}