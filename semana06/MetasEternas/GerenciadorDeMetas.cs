using System;
using System.Collections.Generic;
using System.IO;

public class GerenciadorDeMetas
{
    private const int PontosPorNivel = 1000;

    private static readonly string[] _titulos =
    {
        "Iniciante", "Aprendiz", "Dedicado", "Perseverante", "Mestre", "Lenda Eterna"
    };

    private List<Meta> _metas;
    private int _pontos;

    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontos = 0;
    }

    public void Iniciar()
    {
        string opcao = "";
        while (opcao != "6")
        {
            Console.WriteLine();
            ExibirInfoJogador();
            Console.WriteLine();
            Console.WriteLine("Opções do menu:");
            Console.WriteLine("  1. Criar nova meta");
            Console.WriteLine("  2. Listar metas");
            Console.WriteLine("  3. Salvar metas");
            Console.WriteLine("  4. Carregar metas");
            Console.WriteLine("  5. Registrar evento");
            Console.WriteLine("  6. Sair");
            Console.Write("Selecione uma opção do menu: ");
            opcao = Console.ReadLine() ?? "6";

            switch (opcao)
            {
                case "1": CriarMeta(); break;
                case "2": ListarDetalhesDasMetas(); break;
                case "3": SalvarMetas(); break;
                case "4": CarregarMetas(); break;
                case "5": RegistrarEvento(); break;
                case "6": break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }

    public void ExibirInfoJogador()
    {
        int nivel = CalcularNivel(_pontos);
        int faltam = nivel * PontosPorNivel - _pontos;
        Console.WriteLine($"Você tem {_pontos} pontos.");
        Console.WriteLine($"Nível {nivel} - {ObterTitulo(nivel)} (faltam {faltam} pontos para o próximo nível)");
    }

    public void ListarNomesDasMetas()
    {
        Console.WriteLine("As metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterNome()}");
        }
    }

    public void ListarDetalhesDasMetas()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Você ainda não tem metas.");
            return;
        }

        Console.WriteLine("As metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
        }
    }

    public void CriarMeta()
    {
        Console.WriteLine("Os tipos de metas são:");
        Console.WriteLine("  1. Meta Simples");
        Console.WriteLine("  2. Meta Eterna");
        Console.WriteLine("  3. Meta de Lista de Tarefas");
        Console.WriteLine("  4. Meta Negativa (mau hábito, perde pontos)");
        Console.Write("Qual tipo de meta você gostaria de criar? ");
        string tipo = Console.ReadLine();

        if (tipo != "1" && tipo != "2" && tipo != "3" && tipo != "4")
        {
            Console.WriteLine("Tipo inválido.");
            return;
        }

        string nome = LerTexto("Qual é o nome da sua meta? ");
        string descricao = LerTexto("Qual é uma breve descrição dela? ");
        int pontos = LerNumero(tipo == "4"
            ? "Quantos pontos você perde cada vez que registrar esta meta? "
            : "Qual é a quantidade de pontos associada a esta meta? ");

        switch (tipo)
        {
            case "1":
                _metas.Add(new MetaSimples(nome, descricao, pontos));
                break;
            case "2":
                _metas.Add(new MetaEterna(nome, descricao, pontos));
                break;
            case "3":
                int total = LerNumero("Quantas vezes esta meta precisa ser cumprida para receber o bônus? ");
                int bonus = LerNumero("Qual é o bônus por cumpri-la essa quantidade de vezes? ");
                _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, total, bonus));
                break;
            case "4":
                _metas.Add(new MetaNegativa(nome, descricao, pontos));
                break;
        }
    }

    public void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Você ainda não tem metas.");
            return;
        }

        ListarNomesDasMetas();
        int indice = LerNumero("Qual meta você cumpriu? ") - 1;
        if (indice < 0 || indice >= _metas.Count)
        {
            Console.WriteLine("Meta inválida.");
            return;
        }

        int nivelAnterior = CalcularNivel(_pontos);

        // Polimorfismo: cada tipo de meta decide quantos pontos vale.
        int ganhos = _metas[indice].RegistrarEvento();
        _pontos += ganhos;

        if (ganhos > 0)
        {
            Console.WriteLine($"Parabéns! Você ganhou {ganhos} pontos!");
        }
        else if (ganhos < 0)
        {
            Console.WriteLine($"Você perdeu {-ganhos} pontos.");
        }
        Console.WriteLine($"Agora você tem {_pontos} pontos.");

        int nivelNovo = CalcularNivel(_pontos);
        if (nivelNovo > nivelAnterior)
        {
            Console.WriteLine($"*** SUBIU DE NÍVEL! Agora você é nível {nivelNovo} - {ObterTitulo(nivelNovo)} ***");
        }
    }

    public void SalvarMetas()
    {
        string arquivo = LerTexto("Qual é o nome do arquivo para salvar as metas? ");

        using (StreamWriter saida = new StreamWriter(arquivo))
        {
            saida.WriteLine(_pontos);
            foreach (Meta meta in _metas)
            {
                saida.WriteLine(meta.ObterRepresentacaoEmTexto());
            }
        }

        Console.WriteLine($"Metas salvas em {arquivo}.");
    }

    public void CarregarMetas()
    {
        string arquivo = LerTexto("Qual é o nome do arquivo para carregar as metas? ");
        if (!File.Exists(arquivo))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(arquivo);
        _metas.Clear();
        _pontos = int.Parse(linhas[0]);

        for (int i = 1; i < linhas.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(linhas[i]))
            {
                _metas.Add(CriarMetaAPartirDoTexto(linhas[i]));
            }
        }

        Console.WriteLine($"{_metas.Count} metas carregadas de {arquivo}.");
    }

    // Padrão Factory: recria o objeto certo a partir de uma linha do arquivo.
    private Meta CriarMetaAPartirDoTexto(string linha)
    {
        int posicao = linha.IndexOf(':');
        string tipo = linha.Substring(0, posicao);
        string[] dados = linha.Substring(posicao + 1).Split(Meta.Separador);

        string nome = dados[0];
        string descricao = dados[1];
        int pontos = int.Parse(dados[2]);

        switch (tipo)
        {
            case "MetaSimples":
                return new MetaSimples(nome, descricao, pontos, bool.Parse(dados[3]));
            case "MetaEterna":
                return new MetaEterna(nome, descricao, pontos);
            case "MetaDeListaDeTarefas":
                return new MetaDeListaDeTarefas(nome, descricao, pontos,
                    int.Parse(dados[3]), int.Parse(dados[4]), int.Parse(dados[5]));
            case "MetaNegativa":
                return new MetaNegativa(nome, descricao, pontos);
            default:
                throw new FormatException($"Tipo de meta desconhecido: {tipo}");
        }
    }

    private int CalcularNivel(int pontos)
    {
        return pontos < 0 ? 1 : pontos / PontosPorNivel + 1;
    }

    private string ObterTitulo(int nivel)
    {
        return _titulos[Math.Min(nivel, _titulos.Length) - 1];
    }

    private string LerTexto(string pergunta)
    {
        Console.Write(pergunta);
        string texto = (Console.ReadLine() ?? "").Trim();
        // Remove o separador para não corromper o arquivo salvo.
        return texto.Replace(Meta.Separador.ToString(), "");
    }

    private int LerNumero(string pergunta)
    {
        while (true)
        {
            Console.Write(pergunta);
            string entrada = Console.ReadLine();
            if (entrada == null)
            {
                return 0;
            }
            if (int.TryParse(entrada, out int valor) && valor >= 0)
            {
                return valor;
            }
            Console.WriteLine("Digite um número inteiro (0 ou maior).");
        }
    }
}
