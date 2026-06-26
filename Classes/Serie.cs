namespace Aula07.Classes;

public class Serie : Conteudo
{   
    private int QuantidadeTemporadas;
    private int EpisodiosPorTemporada;

    public Serie(string titulo, string categoria, int anoLancamento, int quantidadeTemporadas, int episodiosPorTemporada) : base(titulo, categoria, anoLancamento)
    {
        if(quantidadeTemporadas < 1)
        {
            throw new Exception("O número mínmo de temporadas é 1.\nPor favor cadastre um número válido.");
        }

        if(episodiosPorTemporada < 1)
        {
            throw new Exception("O número mínmo de episódios por temporadas é 1.\nPor favor cadastre um número válido.");
        }

        QuantidadeTemporadas = quantidadeTemporadas;
        EpisodiosPorTemporada = episodiosPorTemporada;
    }
public override void ExibirInformacoes()

    {
        Console.WriteLine($"     ===== SÉRIE =====");
        Console.WriteLine("");
        Console.WriteLine($" Titulo: {GetTitulo()}");
        Console.WriteLine($" Categoria: {GetCategoria()}");
        Console.WriteLine($" Ano: {GetAnoLancamento()}");
        Console.WriteLine("");
        Console.WriteLine($"Temporadas: {QuantidadeTemporadas}");
        Console.WriteLine($"Episódios por temporada: {EpisodiosPorTemporada}");
        Console.WriteLine("");
        Console.WriteLine("Série com múltiplas temporadas.");
        Console.WriteLine("```");
        Console.ReadLine(); 
    }
}




    

