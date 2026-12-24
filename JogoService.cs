public class JogoService
{
    public static void JogoGuerreiro(Personagem guerreiro)
    {
        Thread.Sleep(2000);
        Console.WriteLine("Capitão: Bem-vindo ao exército, " + guerreiro.Nome + "!");
        Thread.Sleep(3000);
        Console.WriteLine("Capitão: Nós vamos para o campo de batalha daqui a pouco, então tome aqui esta espada.");
        Thread.Sleep(3000);
        Console.WriteLine(guerreiro.Nome + ": Obrigado(a)!");
        Thread.Sleep(3000);
        Console.WriteLine("Capitão: Agora vá, faça uma varredura nos arredores do campo.");
        Thread.Sleep(5000);
        Console.WriteLine("Você anda pelo campo e cutuca uma moita, quando derrepente, um goblin pula e começa uma batalha!");
        Thread.Sleep(3000);
        Goblin goblin = new Goblin();
        Thread.Sleep(3000);
        BatalhaService.IniciarBatalha(guerreiro, false, goblin, false);
        if (BatalhaService.BatalhaVencida())
        {
            Console.WriteLine("Você vence a batalha e corre para falar com o capitão do ocorrido.");
            Thread.Sleep(3000);
            Console.WriteLine($"{guerreiro.Nome}: Capitão, estava andando pelo campo e ví um goblin! e até tive que batalhar com ele...");
            Thread.Sleep(3000);
            Console.WriteLine($"Capitão: Intrigante, deveria ser um espião infiltrado... Espere, cuidado! é uma invasão surpresa! exército, mobilizar!");
            Thread.Sleep(3000);
            Console.WriteLine("Todo o exército é alertado e corre para o campo. Não tem muitos inimigos, entre eles goblins e esqueletos.");
            Thread.Sleep(3000);
            Console.WriteLine("Cuidado, você se depara com um goblin correndo em sua direção!");
            Thread.Sleep(3000);
            Goblin goblin2 = new Goblin();
            BatalhaService.IniciarBatalha(guerreiro, false, goblin2, false);
            if (BatalhaService.BatalhaVencida())
            {
                Console.WriteLine("Você derrota o goblin, mas agora, há um esqueleto vindo!");
                Thread.Sleep(3000);
                Esqueleto esqueleto = new Esqueleto();
                BatalhaService.IniciarBatalha(guerreiro, false, goblin, false);
                if (BatalhaService.BatalhaVencida())
                {
                    Console.WriteLine("Você derrota este esqueleto. Pelo visto, o resto dos invasores foram neutralizados pelos outros soldados. ");
                    Thread.Sleep(3000);
                    Console.WriteLine("Você vai até o Capitão para informar sobre suas batalhas.");
                    Thread.Sleep(3000);
                    Console.WriteLine($"{guerreiro.Nome}: Capitão, estou bem e derrotei alguns inimigos, e você e os outros, estão bem? ");
                    Thread.Sleep(3000);
                    Console.WriteLine($"Capitão: Parabéns, {guerreiro.Nome}, estou bem sim, não posso dizer o mesmo de outros integrantes...");
                    Thread.Sleep(3000);
                    Console.WriteLine($"Capitão: Tiveram vários feridos. Isto está ficando cada vez mais difícil e perigoso. Acho que devemos mudar de planos.");
                    Thread.Sleep(3000);
                    Console.WriteLine($"Capitão: Vamos ter que ir para a guerra mais cedo! vamos enfrentar cara a cara nossos inimigos. Vamos acabar com isso!");
                    
                }
                else
                {
                    Console.WriteLine("Você foi derrotado! Fim de jogo.");
                }

            }
        }
        else
        {
            Console.WriteLine("Você foi derrotado! Fim de jogo.");
        }
    }
}