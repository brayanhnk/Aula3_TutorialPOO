using System;

namespace POO_1.Models
{
    public class Livro
    {
        public string Titulo {get; set;}
        public string Autor {get; set;}
        public string ISBN {get; set;}
        public int AnoPublicacao {get; set;}
        public int Paginas {get; set;}
        public bool Disponivel {get; private set;}

        public Livro(string titulo, string autor, string isbn, int ano, int paginas)
        {
            Titulo = titulo;
            Autor = autor;
            ISBN = isbn;
            AnoPublicacao = ano;
            Paginas = paginas;
            Disponivel = true;
        }


        public void Emprestar()
        {
            if (Disponivel)
            {
                Disponivel = false;
                Console.WriteLine($"Livro '{Titulo}' emprestado com sucesso!");
            }
            else
            {
                Console.WriteLine($"Livro '{Titulo}' não está disponivel para empréstimo!");
            }
        }


        public void Devolver()
        {
            if (!Disponivel)
            {
                Disponivel = true;
                Console.WriteLine($"Livro '{Titulo}' devolvido com sucesso!");
            }
            else
            {
                Console.WriteLine($"Livro '{Titulo}' já esta disponivel!");
            }
        }


        public void ExibirInformacoes()
        {
            Console.WriteLine($"\n--- Informações do Livro ---");
            Console.WriteLine($"Titulo: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"ISBN: {ISBN}");
            Console.WriteLine($"Ano: {AnoPublicacao}");
            Console.WriteLine($"Paginas: {Paginas}");
            Console.WriteLine($"Status: {((Disponivel)?"Disponivel" : "Emprestado")}");
        }

    }
}