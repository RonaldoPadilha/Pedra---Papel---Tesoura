namespace PedraPapelTesoura.ConsoleApp.Entidades;

public static class Jogador
{
    public static int ObterEscolhaJogador()
    {
        int escolhaJogador;

        do // Vai executar pelo menos uma vez
        {
            Console.Clear();
            Console.WriteLine("-----------------------------");

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Pedra");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(", ");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Papel");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(", ");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Tesoura");
            Console.ResetColor();

            Console.WriteLine("-----------------------------");
            Console.WriteLine("1 - Pedra");
            Console.WriteLine("2 - Papel");
            Console.WriteLine("3 - Tesoura");
            Console.WriteLine("-----------------------------");

            Console.Write("Digite uma opção válida: ");
            string? stsEscolhaJogador = Console.ReadLine(); // ? = pode ser que a string venha vazio

            Console.WriteLine("----------------------------------------");

            if (stsEscolhaJogador == "1" || stsEscolhaJogador == "2" || stsEscolhaJogador == "3")
            {
                escolhaJogador = Convert.ToInt32(stsEscolhaJogador);
                break;
            }
        } while (true);

        return escolhaJogador;
    }
}
