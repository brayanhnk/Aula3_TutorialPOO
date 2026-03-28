using System;
using AulaPOO.Interfaces;

namespace AulaPOO.Models
{
    public class Revista : IEmprestavel
    {
        public string Titulo {get; set;}
        public int Edicao {get; set;}
        public int Ano {get; set;}
        public bool Disponivel {get; private set;}
        public Usuario _usuarioAtual;


        public Revista(string titulo, int edicao, int ano)
        {
            Titulo = titulo;
            Edicao = edicao;
            Ano = ano;
            Disponivel = true;
        }


        public void Emprestar(Usuario _usuario)
        {
            if (Disponivel)
            {
                Disponivel = false;
                _usuarioAtual = _usuario;
                Console.WriteLine($"Revista {Titulo} foi emprestada por {_usuario.Nome}");
            }
            else
            {
                Console.WriteLine($"Revissta {Titulo} não está disponível!");
            }
        }


        public void Devolver(Usuario _usuario)
        {
            if (!Disponivel && _usuarioAtual == _usuario)
            {
                Disponivel = true;
                _usuarioAtual = null;
                Console.WriteLine($"Revista {Titulo} devolvida por {_usuario.Nome}");
            }
        }


        public bool VerificarDisponibilidade()
        {
            return Disponivel;
        }


        public void ExibirInformacoes()
        {
            Console.WriteLine($"\n--- Revista ---");
            Console.WriteLine($"Titulo: {Titulo}");
            Console.WriteLine($"Edição: {Edicao}");
            Console.WriteLine($"Ano: {Ano}");
            Console.WriteLine($"Status: {(Disponivel ? "Disponível" : $"Emprestada para {_usuarioAtual?.Nome}")}");
        }

    }




}