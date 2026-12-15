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
        }
        else
        {
            Console.WriteLine("Você foi derrotado! Fim de jogo.");
        }
    }
}