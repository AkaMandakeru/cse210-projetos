using System;

public class MetaSimples : Meta
{
    private bool _estaConcluida;

    public MetaSimples(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _estaConcluida = false;
    }

    // Usado ao carregar do arquivo uma meta que já foi concluída.
    public MetaSimples(string nome, string descricao, int pontos, bool estaConcluida)
        : base(nome, descricao, pontos)
    {
        _estaConcluida = estaConcluida;
    }

    public override int RegistrarEvento()
    {
        if (_estaConcluida)
        {
            Console.WriteLine("Esta meta já foi concluída. Nenhum ponto foi adicionado.");
            return 0;
        }

        _estaConcluida = true;
        return ObterPontos();
    }

    public override bool EstaConcluida()
    {
        return _estaConcluida;
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaSimples:{ObterDadosBaseEmTexto()}{Separador}{_estaConcluida}";
    }
}
