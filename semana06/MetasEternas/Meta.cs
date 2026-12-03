using System;

public abstract class Meta
{
    // Separador usado ao salvar os detalhes no arquivo.
    // Usamos "|" em vez de "," para permitir vírgulas no nome e na descrição.
    public const char Separador = '|';

    private string _nome;
    private string _descricao;
    private int _pontos;

    public Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public string ObterNome()
    {
        return _nome;
    }

    public string ObterDescricao()
    {
        return _descricao;
    }

    public int ObterPontos()
    {
        return _pontos;
    }

    // Registra que a meta foi cumprida e devolve quantos pontos o jogador ganhou (ou perdeu).
    public abstract int RegistrarEvento();

    public abstract bool EstaConcluida();

    public virtual string ObterDetalhesEmTexto()
    {
        string caixa = EstaConcluida() ? "[X]" : "[ ]";
        return $"{caixa} {_nome} ({_descricao})";
    }

    public abstract string ObterRepresentacaoEmTexto();

    // Junta os campos comuns a todas as metas, para as classes filhas não repetirem código.
    protected string ObterDadosBaseEmTexto()
    {
        return $"{_nome}{Separador}{_descricao}{Separador}{_pontos}";
    }
}
