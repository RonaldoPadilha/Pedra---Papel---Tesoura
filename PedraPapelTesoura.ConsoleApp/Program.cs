using PedraPapelTesoura.ConsoleApp.Entidades;

namespace PedraPapelTesoura.ConsoleApp;

class Program
{
    //ponto de entrada
    static void Main() // Ponto de entrada  ----- Main = Maestro da Orquestra
    {
        while (true)
        {
            int escolhaJogador = Jogador.ObterEscolhaJogador();

            int escolhaComputador = Computador.ObterEscolhaComputador();

            Jogo.CompararEscolhas(escolhaJogador, escolhaComputador);

            Console.WriteLine("Deseja jogar novamente? (s/N:) ");
            string? opcaoContinuar = Console.ReadLine()?.ToUpper();

            if (opcaoContinuar != "S")
                break;
        }
    }
}
