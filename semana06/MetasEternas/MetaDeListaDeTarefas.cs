using System;

public class MetaDeListaDeTarefas : Meta
{
    private int _concluidas;
    private int _total;
    private int _bonus;

    public MetaDeListaDeTarefas(string nome, string descricao, int pontos, int total, int bonus)
        : base(nome, descricao, pontos)
    {
        _concluidas = 0;
        _total = total;
        _bonus = bonus;
    }

    // Usado ao carregar do arquivo, quando a meta já tem progresso.
    public MetaDeListaDeTarefas(string nome, string descricao, int pontos, int total, int bonus, int concluidas)
        : base(nome, descricao, pontos)
    {
        _concluidas = concluidas;
        _total = total;
        _bonus = bonus;
    }

    public override int RegistrarEvento()
    {
        if (EstaConcluida())
        {
            Console.WriteLine("Esta meta já foi concluída. Nenhum ponto foi adicionado.");
            return 0;
        }

        _concluidas++;
        int ganhos = ObterPontos();

        if (EstaConcluida())
        {
            Console.WriteLine($"Você completou a lista e ganhou um bônus de {_bonus} pontos!");
            ganhos += _bonus;
        }

        return ganhos;
    }

    public override bool EstaConcluida()
    {
        return _concluidas >= _total;
    }

    public override string ObterDetalhesEmTexto()
    {
        return $"{base.ObterDetalhesEmTexto()} -- Concluída {_concluidas}/{_total} vezes";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaDeListaDeTarefas:{ObterDadosBaseEmTexto()}{Separador}{_total}{Separador}{_bonus}{Separador}{_concluidas}";
    }
}
