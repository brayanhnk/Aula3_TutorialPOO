using System;
using AulaPOO.Interfaces;

namespace AulaPOO.Models
{
    public class DVD : IEmprestavel
    {
        public string Titulo {get; set;}
        public int DuracaoMinutos {get; set;}
        public bool Disponivel {get; private set;}
        private Usuario _usuarioAtual;

        public DVD(string titulo, int duracao)
        {
            Titulo = titulo;
            DuracaoMinutos = duracao;
            Disponivel = true;
        }

        public void Emprestar(Usuario usuario)
        {
            if (Disponivel)
            {
                Disponivel = false;
                _usuarioAtual = usuario;
                Console.WriteLine($"DVD {Titulo} emprestado para {usuario.Nome}");
            }
            else
            {
                Console.WriteLine($"DVD {Titulo} não esta disponivel.");
            }
        }


        public void Devolver(Usuario usuario)
        {
            if(!Disponivel && _usuarioAtual == usuario)
            {
                Disponivel = true;
                _usuarioAtual = null;
                Console.WriteLine($"DVD {Titulo} devolvido por {usuario.Nome}");
            }
        }

        public bool VerificarDisponibilidade() => Disponivel;
    }
    
}