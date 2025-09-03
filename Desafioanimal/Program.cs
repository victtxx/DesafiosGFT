using System;

namespace AnimaisApp
{
    // Classe base
    public class Animal
    {
        public string Nome { get; private set; }

        public Animal(string nome)
        {
            Nome = nome;
        }

        // Método para exibir o nome do animal
        public virtual void Exibir()
        {
            Console.WriteLine(Nome);
        }
    }

    // Classe derivada
    public class Passaro : Animal
    {
        public double Envergadura { get; private set; }

        public Passaro(string nome, double envergadura) : base(nome)
        {
            Envergadura = envergadura;
        }

        // Sobrescreve o método para incluir a envergadura
        public override void Exibir()
        {
            Console.WriteLine($"{Nome}, Envergadura: {Envergadura} m");
        }
    }

    // Programa principal
    class Program
    {
        static void Main(string[] args)
        {
            // Criando um pássaro chamado Rex com envergadura de 1.5m
            Passaro passaro = new Passaro("Rex", 1.5);

            // Exibindo a descrição
            passaro.Exibir();

            Console.ReadKey(); // Aguarda antes de fechar
        }
    }
}
