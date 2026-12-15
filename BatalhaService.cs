public class BatalhaService
{
    static bool JogadorVencedor = false;
    public static void IniciarBatalha(Personagem jogador, bool turnoJogador, Inimigo inimigo, bool turnoInimigo)
    {
        JogadorVencedor = false;
        Console.WriteLine($"A batalha começou! {jogador.Nome} vs {inimigo.GetType().Name}");
        while (jogador.Vida > 0 && inimigo.Vida > 0)
        {
            Thread.Sleep(1000);
            Console.WriteLine($"{jogador.Nome}: {jogador.Vida}");
            Thread.Sleep(1000);
            Console.WriteLine($"{inimigo.GetType().Name}: {inimigo.Vida}");
            Thread.Sleep(1000);
            turnoJogador = true;
            while (turnoJogador)
            {
                Thread.Sleep(1000);
                Console.WriteLine("Escolha uma ação: 1 - Atacar, 2 - Curar");
                string acaoBatalhaJogador = Console.ReadLine();
                switch (acaoBatalhaJogador)
                {
                    case "1":
                        jogador.Atacar(inimigo);
                        Thread.Sleep(1000);
                        turnoJogador = false;
                        break;
                    case "2":
                        jogador.Curar(10);
                        Thread.Sleep(1000);
                        turnoJogador = false;
                        break;
                    default:
                        Console.WriteLine("Ação inválida. Tente novamente.");
                        break;
                }
                if (inimigo.Vida <= 0 ){
                break;
            }
                else{
            turnoInimigo = true;
                }
            }
            while (turnoInimigo){
                inimigo.Atacar(jogador);
                Thread.Sleep(1000);
                turnoInimigo = false;
            }
            if (jogador.Vida <= 0)
            {
                JogadorVencedor = false;
                Console.WriteLine($"{jogador.Nome} foi derrotado!");
                Console.WriteLine("GAME OVER");
                break;
                
            }
            if (inimigo.Vida <= 0 )
            {
                Console.WriteLine($"{inimigo.GetType().Name} foi derrotado!");
                Console.WriteLine("VITÓRIA!");
                JogadorVencedor = true;
                break;
            }
        }
    }
    public static bool BatalhaVencida()
    {
        return JogadorVencedor;
    }
}