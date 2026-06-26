namespace Aula07.Classes;

public class Menu
{
    private int OpcaoAcessoMenu;
    public List<Conteudo> Lista = new List<Conteudo>();
    private string MenuTitulo;
    private int MenuAnoLancamento;
    private int MenuDuracaoMinutos;
    private int MenuQuantidadeTemporadas;
    private int MenuEpisodiosPorTemporada;
    private string MenuNomeApresentador;
    private int MenuQuantidadeEpisodios;

    public void AbrirMenu()
    {
        bool loopAbrirMenu = true;
        bool desligar_ = true;

        while (loopAbrirMenu)
        {
            Console.WriteLine("\nSistema de gestao de cadastro da\n Nossa Plataforma de Streaming\n\nDigite o número correspondente a opção que deseja.");
            Console.WriteLine("1 - Cadastrar conteúdos");
            Console.WriteLine("2 - Listar conteúdos");
            Console.WriteLine("3 - Buscar conteúdo por título");
            Console.WriteLine("4 - Remover conteúdos");
            Console.WriteLine("0 - Sair");

            //validacao do recebimento do numero
            //recebendo o numero em string
            string opcaoAcessoMenuRecebida = Console.ReadLine();
            int opcaoAcessoMenuConvertida;

            if(int.TryParse(opcaoAcessoMenuRecebida, out opcaoAcessoMenuConvertida) && opcaoAcessoMenuConvertida >= 0 && opcaoAcessoMenuConvertida <= 4 && !string.IsNullOrWhiteSpace(opcaoAcessoMenuRecebida))
                {   
                    switch(opcaoAcessoMenuConvertida)
                    {
                        case 1:
                        {
                            CadastrarConteudo();
                            RetornarMenu();
                            break;
                        }
                        case 2:
                        {
                            ListarConteudos();
                            RetornarMenu();
                            break;        
                        }
                        case 3:
                        {    
                            BuscarConteudoPorTitulo();
                            RetornarMenu();
                            break;
                        }
                        case 4:
                        {
                            RemoverConteudo();
                            RetornarMenu();
                            break;
                        }
                        case 0:
                        {
                            desligar_ = false;
                            break;
                        }
                    }
                    loopAbrirMenu = false;
                }

                if(desligar_== false)
                {
                    Console.WriteLine("Até a próxima!");
                    Console.ReadLine();
                    loopAbrirMenu = false;
                }
                else
                {
                    Console.WriteLine("********************");
                    Console.WriteLine("");
                    Console.WriteLine("Digite um número de 1 a 5, conforme opções do menu.\nDigite enter para tentar novamente");
                    Console.WriteLine("");
                    Console.WriteLine("********************");
                    Console.ReadLine();
                }
                }
    }

    // - cadastrar conteúdos
    public void CadastrarTipoConteudo()
    {
        bool loopAbrirCadastroConteudo = true;

        while(loopAbrirCadastroConteudo)
        {
            Console.WriteLine("Digite o número correspondente ao tipo de conteudo que deseja cadastrar.");
            Console.WriteLine("1 - Filme");
            Console.WriteLine("2 - Serie");
            Console.WriteLine("3 - Podcast");

            string opcaoAcessoMenuRecebida = Console.ReadLine();

            if(int.TryParse(opcaoAcessoMenuRecebida, out int opcaoAcessoMenuConvertida)  && opcaoAcessoMenuConvertida >= 1 && opcaoAcessoMenuConvertida <= 3 && !string.IsNullOrWhiteSpace(opcaoAcessoMenuRecebida))
                {
                    switch(opcaoAcessoMenuConvertida)
                    {
                        case 1:
                        {
                            bool loopDuracaoFilme = true;
                            while(loopDuracaoFilme)
                            {
                                Console.WriteLine("Informe o tempo de duracao do filmes em minutos:");
                                string duracaoFilmeRecebido = Console.ReadLine();
                                if(int.TryParse(duracaoFilmeRecebido, out int duracaoFilmeConvertida) && duracaoFilmeConvertida >= 1 && !string.IsNullOrWhiteSpace(duracaoFilmeRecebido))
                                {
                                    MenuDuracaoMinutos = duracaoFilmeConvertida;
                                    string MenuCategoria = "Filme";
                                    
                                    // Criar objeto Filme e adicionar à lista
                                    Filme filme = new Filme(MenuTitulo, MenuCategoria, MenuAnoLancamento, MenuDuracaoMinutos);
                                    Lista.Add(filme);
                                    filme.SetId(Lista.Count);
                                    
                                    Console.WriteLine("\n*** Filme cadastrado com sucesso! ***\n");
                                    loopDuracaoFilme = false;
                                }
                                else
                                {
                                    Console.WriteLine("********************");
                                    Console.WriteLine("");
                                    Console.WriteLine("Digite em minutos o tempo de duracao.\nDigite enter para tentar novamente");
                                    Console.WriteLine("");
                                    Console.WriteLine("********************");
                                    Console.ReadLine();
                                }
                            }
                            break;
                        }
                        case 2:
                        {                   
                            bool loopQuantidadeTemporadas = true;
                            bool loopEpisodiosTemporada = true;
                            
                            while(loopQuantidadeTemporadas)
                            {
                                Console.WriteLine("Informe quantas temporadas tem a série");
                                string quantidadeTemporadasRecebido = Console.ReadLine();
                                if(int.TryParse(quantidadeTemporadasRecebido, out int quantidadeTemporadasConvertido) && quantidadeTemporadasConvertido >= 1 && !string.IsNullOrWhiteSpace(quantidadeTemporadasRecebido))
                                {
                                    MenuQuantidadeTemporadas = quantidadeTemporadasConvertido;
                                    loopQuantidadeTemporadas = false;
                                }
                                else
                                {
                                    Console.WriteLine("********************");
                                    Console.WriteLine("");
                                    Console.WriteLine("Digite em numeros quantas temporadas tem a Série que deseja cadastrar.\nDigite enter para tentar novamente");
                                    Console.WriteLine("");
                                    Console.WriteLine("********************");
                                    Console.ReadLine();
                                }
                            }

                            while(loopEpisodiosTemporada)
                            {
                                Console.WriteLine("Informe quantos episodios por temporada tem a série");
                                string episodiosTemporadaRecebido = Console.ReadLine();
                                if(int.TryParse(episodiosTemporadaRecebido, out int episodiosTemporadaConvertido) && episodiosTemporadaConvertido >= 1 && !string.IsNullOrWhiteSpace(episodiosTemporadaRecebido))
                                {   
                                    MenuEpisodiosPorTemporada = episodiosTemporadaConvertido;
                        string             MenuCategoria = "Serie";
                                    
                                    // Criar objeto Serie e adicionar à lista
                                    Serie serie = new Serie(MenuTitulo, MenuCategoria, MenuAnoLancamento, MenuQuantidadeTemporadas, MenuEpisodiosPorTemporada);
                                    Lista.Add(serie);
                                    serie.SetId(Lista.Count);
                                    
                                    Console.WriteLine("\n*** Série cadastrada com sucesso! ***\n");
                                    loopEpisodiosTemporada = false;
                                }
                                else
                                {
                                    Console.WriteLine("********************");
                                    Console.WriteLine("");
                                    Console.WriteLine("Digite em numeros quantos episodios por temporada tem a Série que deseja cadastrar.\nDigite enter para tentar novamente");
                                    Console.WriteLine("");
                                    Console.WriteLine("********************");
                                    Console.ReadLine();
                                }
                            }
                            break;
                        }
                        case 3:
                        {
                        
                            bool loopQuantidadeEpisodios = true;
                            
                            //recebendo nome apresentador
                            Console.WriteLine("Digite o nome do apresentador do PodCast");
                            string nomeApresentadorRecebido = Console.ReadLine();
                            if(string.IsNullOrWhiteSpace(nomeApresentadorRecebido))
                                {   
                                    MenuNomeApresentador = "Nome do apresentador nao informado";
                                    Console.WriteLine("Apresentador não informado. Nao há problemas em não informá-lo");
                                }
                            else
                                {
                                    MenuNomeApresentador = nomeApresentadorRecebido;
                                }

                            //recebendo e validando quantidade de episodios
                            while(loopQuantidadeEpisodios)
                                {
                                    Console.WriteLine("Informe quantidade de episodios do PodCast");
                                    string quantidadeEpisodiosRecebido = Console.ReadLine();
                                    if(int.TryParse(quantidadeEpisodiosRecebido, out int quantidadeEpisodiosConvertido) && quantidadeEpisodiosConvertido >= 1 && !string.IsNullOrWhiteSpace(quantidadeEpisodiosRecebido))
                                    {
                                        MenuQuantidadeEpisodios = quantidadeEpisodiosConvertido;
                            string             MenuCategoria = "Podcast";
                                        
                                        // Criar objeto Podcast e adicionar à lista
                                        Podcast podcast = new Podcast(MenuTitulo, MenuCategoria, MenuAnoLancamento, MenuNomeApresentador, MenuQuantidadeEpisodios);
                                        Lista.Add(podcast);
                                        podcast.SetId(Lista.Count);
                                        
                                        Console.WriteLine("\n*** Podcast cadastrado com sucesso! ***\n");
                                        loopQuantidadeEpisodios = false;
                                    }
                                    else
                                    {
                                        Console.WriteLine("********************");
                                        Console.WriteLine("");
                                        Console.WriteLine("Digite em numeros a quantidade de episodios do PodCast que deseja cadastrar.\nDigite enter para tentar novamente");
                                        Console.WriteLine("");
                                        Console.WriteLine("********************");
                                        Console.ReadLine();
                                    }
                                }
                            break;
                        }
                    }
                loopAbrirCadastroConteudo = false;
                }
            else
            {   
                Console.WriteLine("********************");
                Console.WriteLine("");
                Console.WriteLine("Digite um número de 1 a 3 correspondente a um tipo de conteúdo.\nDigite enter para tentar novamente");
                Console.WriteLine("");
                Console.WriteLine("********************");
                Console.ReadLine();
            }
        }
    
        AbrirMenu();
    }

    public void CadastrarConteudo()
    {   
        bool loopNomeTitulo = true;
        bool loopAnoLancamento = true;

        while (loopNomeTitulo)
        {
            System.Console.WriteLine("Informe o nome do título:");
            string tituloRecebido = Console.ReadLine();

            if(!String.IsNullOrWhiteSpace(tituloRecebido))
            {
                MenuTitulo = tituloRecebido;
                loopNomeTitulo = false;
            }

            else
            {
                Console.WriteLine("********************");
                Console.WriteLine("");
                System.Console.WriteLine("Voce precisa informar o nome do Titulo.\nDigite enter para tentar novamente");
                Console.WriteLine("");
                Console.WriteLine("********************");
                Console.ReadLine();
            }
        }

        // Recebendo Ano de Lançamento
        while (loopAnoLancamento)

        {
            System.Console.WriteLine("Informe o ano de Lançamento:");
            string anoLancamentoRecebido = Console.ReadLine();

            if(int.TryParse(anoLancamentoRecebido, out int anoLancamentoConvertido) && !String.IsNullOrWhiteSpace(anoLancamentoRecebido) && anoLancamentoConvertido >= 1895 && anoLancamentoConvertido <= 2026)
            {
                MenuAnoLancamento = anoLancamentoConvertido;
                loopAnoLancamento = false;
            }

            else
            {
                Console.WriteLine("********************");
                Console.WriteLine("");
                System.Console.WriteLine("Voce precisa informar um ano entre 1895 e 2026.\nDigite enter para tentar novamente");
                Console.WriteLine("");
                Console.WriteLine("********************");
                Console.ReadLine();
            }
        }

        CadastrarTipoConteudo();
    }


    public void ListarConteudos()
    {
        Console.WriteLine("**********************************");
        Console.WriteLine("Listagem de Conteudos Disponiveis:");
        Console.WriteLine("**********************************");
        foreach(Conteudo c in Lista)
        {
            Console.WriteLine($"ID: {c.GetId()} || Titulo: {c.GetTitulo()} || Categoria: {c.GetCategoria()} || Ano de Lançamento: {c.GetAnoLancamento()}");
        }
    }

    public void RetornarMenu()
    {
        Console.WriteLine("\n*****************\n\n    Tecle entra para voltar ao menu.");
        Console.ReadLine();
        AbrirMenu();
    }

    public void BuscarConteudoPorTitulo()
    {
        Console.WriteLine("\nEscreva o nome do título que deseja localizar\n");
        string tituloConteudoBuscado;
        bool loopBuscarConteudoPorTitulo = true;
        bool loopExibirConteudoDetalhado = true;
        bool encontrado_ = false;
        
        while(loopBuscarConteudoPorTitulo)
        {
            Console.WriteLine($"Nome do titulo a buscar: {tituloConteudoBuscado = Console.ReadLine().ToUpper()}\n");
            
            if(string.IsNullOrWhiteSpace(tituloConteudoBuscado))
            {
                Console.WriteLine("**************\n############");
                Console.WriteLine("\nTítulo nao encontrado_. Tente novamente. Ou TECLE 0 para sair\n");
                Console.WriteLine("**************\n############");
                Console.WriteLine($"\nNome do titulo a buscar:");
            }

            foreach (Conteudo c in Lista)
            {
                string TituloEncontrado_encontrado_ = c.GetTitulo().ToUpper();
                if(TituloEncontrado_encontrado_ == tituloConteudoBuscado)
                {
                    Console.WriteLine("**************\n############");
                    Console.WriteLine($"ID: {c.GetId()} || Titulo: {c.GetTitulo()} || Categoria: {c.GetCategoria()} || Ano de Lançamento: {c.GetAnoLancamento()}");
                    Console.WriteLine("**************\n############");
                    
                    while(loopExibirConteudoDetalhado)
                    {    
                        Console.WriteLine("Você deseja visualizar os detalhes deste conteúdo? Digite sim ou nao");
                        string visualizarDetalhes = Console.ReadLine();

                        if(visualizarDetalhes.ToUpper() == "SIM")
                        {
                            c.ExibirInformacoes();
                            loopExibirConteudoDetalhado = false;
                            loopBuscarConteudoPorTitulo = false;
                            encontrado_ = true;
                        }

                        if(visualizarDetalhes.ToUpper() == "NAO")
                        {
                            loopExibirConteudoDetalhado = false;
                            loopBuscarConteudoPorTitulo = false;
                            encontrado_ = true;
                        }

                        if(string.IsNullOrWhiteSpace(visualizarDetalhes) || visualizarDetalhes.ToUpper() != "SIM" && visualizarDetalhes.ToUpper() != "NAO")
                        {
                            Console.WriteLine("**************\n############");
                            Console.WriteLine("Resposta invalida.\n Digite SIM se desejas visualizar os detalhes deste conteúdo\nDigite NAO caso desejas retornar ao menu.");
                            Console.WriteLine("**************\n############");
                        }
                    }    

                    encontrado_ = true;
                }  
            }

            if(tituloConteudoBuscado == "0")
            {
                loopBuscarConteudoPorTitulo = false;
            }

            if(!string.IsNullOrWhiteSpace(tituloConteudoBuscado) && !encontrado_)
            {
                Console.WriteLine("**************\n############");
                Console.WriteLine("\nTítulo nao encontrado. Tente novamente ou TECLE 0 para SAIR.\n");
                Console.WriteLine("**************\n############");
                Console.WriteLine($"\nNome do titulo a buscar:");
            }
    }
    }

    public void RemoverConteudo()

    {
        Console.WriteLine("\nEscreva o nome do título que deseja remover\n");
        string tituloConteudoBuscado;
        bool loopBuscarConteudoPorTitulo = true;
        bool loopExibirConteudoDetalhado = true;
        bool encontrado_ = false;
        Conteudo conteudoParaRemover = null!;
        
        
        while(loopBuscarConteudoPorTitulo)
        {
            Console.WriteLine($"Nome do titulo a remover: {tituloConteudoBuscado = Console.ReadLine().ToUpper()}\n");
            
            if(string.IsNullOrWhiteSpace(tituloConteudoBuscado))
            {
                Console.WriteLine("**************\n############");
                Console.WriteLine("\nTítulo nao encontrado_. Tente novamente. Ou TECLE 0 para sair\n");
                Console.WriteLine("**************\n############");
                Console.WriteLine($"\nNome do titulo a remover:");
            }

            foreach (Conteudo c in Lista)
            {
                string TituloEncontrado_encontrado_= c.GetTitulo().ToUpper();
                if(TituloEncontrado_encontrado_ == tituloConteudoBuscado)
                {
                    Console.WriteLine("**************\n############");
                    Console.WriteLine($"ID: {c.GetId()} || Titulo: {c.GetTitulo()} || Categoria: {c.GetCategoria()} || Ano de Lançamento: {c.GetAnoLancamento()}");
                    Console.WriteLine("**************\n############");

                    while(loopExibirConteudoDetalhado)
                    {    
                        Console.WriteLine("Você deseja remover este conteúdo do catalogo? Digite sim ou nao");
                        string visualizarDetalhes = Console.ReadLine();

                        if(visualizarDetalhes.ToUpper() == "SIM")
                        {
                            conteudoParaRemover = c;
                            loopExibirConteudoDetalhado = false;
                            loopBuscarConteudoPorTitulo = false;
                            encontrado_ = true;
                            Console.WriteLine("\nTitulo removido do catálogo.\n");
                        }

                        if(visualizarDetalhes.ToUpper() == "NAO")
                        {
                            loopExibirConteudoDetalhado = false;
                            loopBuscarConteudoPorTitulo = false;
                            encontrado_ = true;
                        }

                        if(string.IsNullOrWhiteSpace(visualizarDetalhes) || visualizarDetalhes.ToUpper() != "SIM" && visualizarDetalhes.ToUpper() != "NAO")
                        {
                            Console.WriteLine("**************\n############");
                            Console.WriteLine("Resposta invalida.\n Digite SIM se desejas remover este conteúdo do catalogo\nDigite NAO caso desejas retornar ao menu.");
                            Console.WriteLine("**************\n############");
                        }
                    }    

                    encontrado_ = true;
                } 
            }
            Lista.Remove(conteudoParaRemover);

            if(tituloConteudoBuscado == "0")
            {
                loopBuscarConteudoPorTitulo = false;
            }

            if(!string.IsNullOrWhiteSpace(tituloConteudoBuscado) && !encontrado_)
            {
                Console.WriteLine("**************\n############");
                Console.WriteLine("\nTítulo nao encontrado. Tente novamente ou TECLE 0 para SAIR.\n");
                Console.WriteLine("**************\n############");
                Console.WriteLine($"\nNome do titulo a buscar:");
            }
        }
    }

}
