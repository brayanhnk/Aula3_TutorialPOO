using System;
using System.Collections.Generic;

namespace POO_1.Models
{
    public class Usuario
    {
        private string _nome;
        private int _idade;
        private List<Livro> _livrosEmprestados;


        public string Nome
        {
            get{return _nome;}
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nome não pode ser vazio!");
                _nome = value;
            
            }

        }


        public int Idade
        {
            get {return _idade;}
            set
            {
                if(value < 0 || value > 150)
                    throw new ArgumentException("Idade invalida!");
                _idade = value;
            }
        }


        public string Email{get; set;}
        public string Telefone{get; set;}

        public int QuantidadeLivrosEmprestados => _livrosEmprestados.Count;


        public Usuario(string nome, int idade, string email)
        {
            Nome = nome;
            Idade = idade;
            Email = email;
            _livrosEmprestados = new List<Livro>();
        }


        public void AdicionarLivro(Livro livro)
        {
            if(QuantidadeLivrosEmprestados < 3)
            {
                _livrosEmprestados.Add(livro);
                Console.WriteLine($"Livro '{livro.titulo}' adicionado ao usuário {Nome}");
            }
            else
            {
                Console.WriteLine($"Usuário {Nome} já atingiu o limite de 3 livros!");
            }
        }


        public void RemoverLivro(Livro livro)
        {
            if (_livrosEmprestados.Remove(livro))
            {
                Console.WriteLine($"Livro '{livro.Titulo}' removido do usuário {Nome}");
            }
        }


        public void ListarLivros()
        {
            Console.WriteLine($"\n--- Livros emprestados por {Nome} ---");
            if(_livrosEmprestados.Count == 0)
            {
                Console.WriteLine("Nenhum livro emprestado.");
                return;
            }

            foreach(var livro in _livrosEmprestados)
            {
                Console.WriteLine($"- {livro.Titulo} por {livro.Autor}");
            }
        }


    }
}