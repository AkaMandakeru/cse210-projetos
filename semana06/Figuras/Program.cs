using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Testes individuais de cada classe
        Quadrado quadrado = new Quadrado("Vermelho", 3);
        Console.WriteLine($"Quadrado - Cor: {quadrado.ObterCor()}, Área: {quadrado.ObterArea()}");

        Retangulo retangulo = new Retangulo("Azul", 4, 5);
        Console.WriteLine($"Retângulo - Cor: {retangulo.ObterCor()}, Área: {retangulo.ObterArea()}");

        Circulo circulo = new Circulo("Verde", 2);
        Console.WriteLine($"Círculo - Cor: {circulo.ObterCor()}, Área: {circulo.ObterArea():F2}");

        Console.WriteLine();

        // Polimorfismo: uma única lista com figuras de tipos diferentes
        List<Figura> figuras = new List<Figura>
        {
            new Quadrado("Amarelo", 6),
            new Retangulo("Roxo", 2.5, 8),
            new Circulo("Laranja", 1.5)
        };

        Console.WriteLine("Figuras na lista:");
        foreach (Figura figura in figuras)
        {
            Console.WriteLine($"Cor: {figura.ObterCor()}, Área: {figura.ObterArea():F2}");
        }
    }
}
