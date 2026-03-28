using System;

namespace AulaPOO.Models
{
    public class UsuarioPremium : Usuario
    {
        public DateTime DataExpiracao {get; set;}
        public decimal Desconto {get; set;}


        public UsuarioPremium(string nome, int idade, string email, decimal desconto)
            : base(nome, idade, email)
        {
            DataExpiracao = DateTime.Now.AddYears(1);
            Desconto = desconto;
        }


        public void RenovarAssinatura()
        {
            DataExpiracao = DateTime.Now.AddYears(1);
            Console.WriteLine($"Assinatura renovada para {Nome} até {DataExpiracao:dd/MM/yyyy}");
        }


        public new void AdicionarLivro(Livro livro)
        {
            if (QuantidadeLivrosEmprestados < 3)
            {
                base.AdicionarLivro(livro);
            }
            else
            {
                Console.WriteLine($"Usuario Premium {Nome} atingiu o limite de 3 livros!");
            }
        }

    }












}