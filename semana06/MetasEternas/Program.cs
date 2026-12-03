using System;

// Além dos requisitos:
// 1. Gamificação com níveis: a cada 1000 pontos o jogador sobe de nível e ganha um
//    título (Iniciante, Aprendiz, Dedicado, Perseverante, Mestre, Lenda Eterna).
//    O programa mostra quantos pontos faltam para o próximo nível e avisa quando sobe.
// 2. Novo tipo de meta: Meta Negativa (classe MetaNegativa), para maus hábitos.
//    Cada vez que é registrada, o jogador PERDE pontos.
// 3. Metas simples ou de lista já concluídas não dão pontos se forem registradas de novo.
// 4. Entradas numéricas são validadas e carregar um arquivo inexistente não trava o programa.

class Program
{
    static void Main(string[] args)
    {
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();
        gerenciador.Iniciar();
    }
}
