using System;

namespace CinemaApp
{
    // Classe para gerenciar um ingresso de cinema
    public class Ingresso
    {
        public string Filme { get; private set; }
        public decimal Preco { get; private set; }
        public int QuantidadeDisponivel { get; private set; }


        public Ingresso(string filme, decimal preco, int quantidadeInicial)
        {
            Filme = filme;
            Preco = preco;
            QuantidadeDisponivel = quantidadeInicial;
        }

        // Método para comprar ingressos
        public bool Comprar(int quantidade)
        {
            if (quantidade <= 0)
            {
                Console.WriteLine("Quantidade inválida!");
                return false;
            }

            if (QuantidadeDisponivel >= quantidade)
            {
                QuantidadeDisponivel -= quantidade;
                Console.WriteLine($"Compra realizada: {quantidade} ingresso(s).");
                return true;
            }
            else
            {
                Console.WriteLine("Ingressos insuficientes!");
                return false;
            }
        }


        public void ExibirDados()
        {
            Console.WriteLine($"Filme: {Filme}, Preço: R${Preco}, Disponíveis: {QuantidadeDisponivel}");
        }
    }

    // Programa principal
    class Program
    {
        static void Main(string[] args)
        {
            // Criando ingresso com 10 disponíveis
            Ingresso ingresso = new Ingresso("Aventura Épica", 30.00m, 10);


            ingresso.Comprar(2);


            ingresso.ExibirDados();

            Console.ReadKey();
        }
    }
}
