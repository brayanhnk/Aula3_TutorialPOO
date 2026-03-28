using System;
using System.Linq;
using System.Collections.Generic;
using AulaPOO.Models;

namespace AulaPOO.Utils
{
    public class BibliotecaRelatorio
    {
        public void GerarEstatisticas(List<Livro> livros, List<Usuario> usuarios)
        {
            Console.WriteLine("\n--- RELATÓRIO ESTATÍSTICO ---");
            Console.WriteLine($"Total de Livros: {livros.Count()}");
            Console.WriteLine($"Livros emprestados: {livros.Count(l => !l.Disponivel)}");
            Console.WriteLine($"Total de Usuários: {usuarios.Count()}");

            int totalPremium = usuarios.Count(u => u is UsuarioPremium);
            Console.WriteLine($"Usuarios Premium: {totalPremium}");
        }

    }

}