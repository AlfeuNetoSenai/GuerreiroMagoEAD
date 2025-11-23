using System;

namespace JogoSimples
{
    public interface IPersonagem
    {
        string Nome { get; }
        int Vida { get; set; }
        int Ataque { get; }
        int Defesa { get; }

        int Atacar();
        void ReceberAtaque(int dano);
    }

    public class Mago : IPersonagem
    {
        public string Nome { get; } = "Mago";
        public int Vida { get; set; } = 100;
        public int Ataque { get; } = 30;
        public int Defesa { get; } = 5;

        public int Atacar() => Ataque;

        public void ReceberAtaque(int dano)
        {
            int danoFinal = dano - Defesa;
            if (danoFinal < 0) danoFinal = 0;

            Vida -= danoFinal;
            if (Vida < 0) Vida = 0;

            Console.WriteLine($"{Nome} recebeu {danoFinal} de dano — Vida: {Vida}");
        }
    }

    public class Guerreiro : IPersonagem
    {
        public string Nome { get; } = "Guerreiro";
        public int Vida { get; set; } = 120;
        public int Ataque { get; } = 20;
        public int Defesa { get; } = 10;

        public int Atacar() => Ataque;

        public void ReceberAtaque(int dano)
        {
            int danoFinal = dano - Defesa;
            if (danoFinal < 0) danoFinal = 0;

            Vida -= danoFinal;
            if (Vida < 0) Vida = 0;

            Console.WriteLine($"{Nome} recebeu {danoFinal} de dano — Vida: {Vida}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IPersonagem jogador1 = new Mago();
            IPersonagem jogador2 = new Guerreiro();

            Console.WriteLine("=== Início da Batalha ===\n");

            while (jogador1.Vida > 0 && jogador2.Vida > 0)
            {
                Console.WriteLine($"{jogador1.Nome} ataca!");
                jogador2.ReceberAtaque(jogador1.Atacar());
                Console.WriteLine();

                if (jogador2.Vida <= 0) break;

             
                Console.WriteLine($"{jogador2.Nome} ataca!");
                jogador1.ReceberAtaque(jogador2.Atacar());
                Console.WriteLine();
            }

            Console.WriteLine("=== Fim de Jogo ===");

            if (jogador1.Vida <= 0)
                Console.WriteLine("Guerreiro venceu!");
            else
                Console.WriteLine("Mago venceu!");

            Console.ReadLine();
        }
    }
}
