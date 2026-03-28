using System;

namespace AulaPOO.Models
{
    public string Codigo {get; set;}
    public string Localizacao {get; set;}
    public abstract string Tipo {get; set;}

    public item ItemBiblioteca(string codigo, string localizacao)
    {
        Codigo = codigo;
        localizacao = localizacao;
    }

    public abstract decimal CalcularMulta(int diasAtraso);

    public virtual void ExibirLocalizacao()
    {
        Console.WriteLine($"Código: {Codigo} - Local: {Localizacao}");
    }

}