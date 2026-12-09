using System;
using System.Globalization;

public abstract class Atividade
{
    private static readonly string[] _meses =
    {
        "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez"
    };

    private DateTime _data;
    private int _minutos;

    public Atividade(DateTime data, int minutos)
    {
        _data = data;
        _minutos = minutos;
    }

    public int ObterMinutos()
    {
        return _minutos;
    }

    // Distância em quilômetros.
    public abstract double ObterDistancia();

    // Velocidade em km/h.
    public abstract double ObterVelocidade();

    // Ritmo em minutos por km.
    public abstract double ObterRitmo();

    // Nome da atividade exibido no resumo (ex.: "Corrida").
    public abstract string ObterNome();

    public virtual string ObterResumo()
    {
        string data = $"{_data.Day:00} {_meses[_data.Month - 1]} {_data.Year}";

        // InvariantCulture garante o ponto como separador decimal, como no exemplo da tarefa.
        return string.Format(CultureInfo.InvariantCulture,
            "{0} {1} ({2} min): Distância {3:F1} km, Velocidade: {4:F1} km/h, Ritmo: {5:F2} min por km",
            data, ObterNome(), _minutos, ObterDistancia(), ObterVelocidade(), ObterRitmo());
    }
}
