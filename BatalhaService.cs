class BatalhaService
{
    static bool JogadorVencedor;
    public static void IniciarBatalha(Personagem jogador, bool turnoJogador, bool JogadorVencedor, Inimigo inimigo, bool turnoInimigo, bool InimigoVencedor)
    {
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
                        jogador.atacar(inimigo);
                        Thread.Sleep(1000);
                        turnoJogador = false;
                        break;
                    case "2":
                        jogador.curar(10);
                        Thread.Sleep(1000);
                        turnoJogador = false;
                        break;
                }
                if (inimigo.Vida <= 0 ){
                Console.WriteLine($"{inimigo.GetType().Name} foi derrotado!");
                JogadorVencedor = true;
                InimigoVencedor = false;
                Console.WriteLine("VITÓRIA!");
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
                Console.WriteLine($"{jogador.Nome} foi derrotado!");
                JogadorVencedor = false;
                InimigoVencedor = true;
                Console.WriteLine("GAME OVER");
                break;
                
            }
            if (inimigo.Vida <= 0 )
            {
                Console.WriteLine($"{inimigo.GetType().Name} foi derrotado!");
                JogadorVencedor = true;
                InimigoVencedor = false;
                Console.WriteLine("VITÓRIA!");
                break;
            }
        }
    }
    public bool BatalhaVencida()
    {
        if (JogadorVencedor)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}