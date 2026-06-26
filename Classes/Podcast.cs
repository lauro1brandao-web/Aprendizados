namespace Aula07.Classes;

public class Podcast : Conteudo
{
    private string NomeApresentador;
    private int QuantidadeEpisodios;

    public Podcast(string titulo, string categoria, int anoLancamento, string nomeApresentador, int quantidadeEpisodios) : base(titulo, categoria, anoLancamento)
    {    
        if(string.IsNullOrEmpty(nomeApresentador))
        {
            nomeApresentador = "Apresentador não informado.";
        }

        if(quantidadeEpisodios < 1)
        {
            throw new Exception("A quantidade mínmo de episódios por temporadas é 1.\nPor favor cadastre um número válido.");
        }

        NomeApresentador = nomeApresentador;
        QuantidadeEpisodios = quantidadeEpisodios;
    } 
    
    public override void ExibirInformacoes()

    {
        Console.WriteLine($"     ===== SÉRIE =====");
        Console.WriteLine("");
        Console.WriteLine($" Titulo: {GetTitulo()}");
        Console.WriteLine($" Categoria: {GetCategoria()}");
        Console.WriteLine($" Ano: {GetAnoLancamento()}");
        Console.WriteLine("");
        Console.WriteLine($"Nome do Apresentador: {NomeApresentador}");
        Console.WriteLine($"Quantida de Episódios: {QuantidadeEpisodios}");
        Console.WriteLine("");
        Console.WriteLine("Podcast disponível em áudio.");
        Console.WriteLine("```");
        Console.ReadLine(); 
    }
}  
