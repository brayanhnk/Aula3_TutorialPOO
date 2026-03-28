using System;
using AulaPOO.Models;
using AulaPOO.Services;
using AulaPOO.Utils;

class Program
{
    static void Main(string[] args)
    {
        var biblioteca = new BibliotecaService();
        var relatorio = new BibliotecaRelatorio();

        var livro1 = new Livro("C# Completo", "Nélio Alves", "12345", 2022, 500);
        var livro2 = new Livro("Clean Code", "Robert Martin", "67890", 2008, 464);
        biblioteca.AdicionarLivro(livro1);
        biblioteca.AdicionarLivro(livro2);

        var userComum = new Usuario("João Silva", 25, "joaoemail@gmail.com");
        var userPremium = new Usuario("Antonio Silva", 30, "antoniosilva@gmail.com");
        biblioteca.AdicionarUsuario(userComum);
        biblioteca.AdicionarUsuario(userPremium);

        var livrosDoRobert = biblioteca.BuscarLivrosPorAutor("Robert");
        livrosDoRobert.ForEach(l => Console.WriteLine($"Encontrado: {l.Titulo}"));

        biblioteca.RealizarEmprestimo("12345", "João Silva");
        biblioteca.ProcessarDevolucao(livro1, 3);

        BibliotecaRelatorio.GerarEstatisticas(new System.Collections.Generic.List<Livro> { livro1, livro2 }, 
        new System.Collections.Generic.List<Usuario> { userComum, userPremium });

        var meuDVD = new DVD("Inception", 148);
        meuDVD.Emprestar(userPremium);


    }
}