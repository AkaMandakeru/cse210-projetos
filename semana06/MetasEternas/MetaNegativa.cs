using System;

// Meta para maus hábitos: cada vez que o jogador registra, ele PERDE pontos.
public class MetaNegativa : Meta
{
    public MetaNegativa(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
    }

    public override int RegistrarEvento()
    {
        Console.WriteLine("Que pena! Esse é um hábito que você quer evitar.");
        return -ObterPontos();
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterDetalhesEmTexto()
    {
        return $"[!] {ObterNome()} ({ObterDescricao()}) -- perde {ObterPontos()} pontos";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaNegativa:{ObterDadosBaseEmTexto()}";
    }
}
