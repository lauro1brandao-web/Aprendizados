namespace Aula07.Classes;

public abstract class Conteudo
{
    private int Id;
    private string Titulo;
    private string Categoria;
    private int AnoLancamento;

    public Conteudo(string titulo, string categoria, int anoLancamento)
    {
        //IDs duplicados
        Id = 0;
        
        //título vazio
        if(String.IsNullOrWhiteSpace(titulo))
        {
            throw new Exception("Voce precisa informar o nome do Titulo.");
        }
        Titulo = titulo;

        //categoria vazia
        if(String.IsNullOrWhiteSpace(categoria))
        {
            throw new Exception("Voce precisa informar o nome da Categoria");
        }
        Categoria = categoria;

        //- ano inválido

        if(anoLancamento < 1895 || anoLancamento > 2026)
        {
            throw new Exception("Voce precisa informar um ano de lancamento entre 1895 e 2026");
        }
        AnoLancamento = anoLancamento;
    }


    public int GetId()
    {
        return Id;
    }

    public void SetId(int novoId)
    {
        Id = novoId;
    }

    public string GetTitulo()
    {
        return Titulo;
    }

    public int GetAnoLancamento()
    {
        return AnoLancamento;
    }

    public string GetCategoria()
    {
        return Categoria;
    }

    public abstract void ExibirInformacoes();
}