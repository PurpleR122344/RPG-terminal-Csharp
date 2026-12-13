class JogoService
{
    public static void JogoGuerreiro(Personagem guerreiro){
        Thread.Sleep(2000);
        Console.WriteLine($"Capitão: Bem-vindo ao exército, {guerreiro.Nome}!");
        Thread.Sleep(3000);
        Console.WriteLine($"Capitão: Nós vamos para o campo de batalha daqui a pouco, então tome aqui esta espada.");
        Thread.Sleep(5000);
        Console.WriteLine($"{guerreiro.Nome}: Obrigado(a)!");
        Thread.Sleep(3000);
        Console.WriteLine($"Capitão: Agora vá, faça uma varredura nos arredores do campo.");
        Thread.Sleep(5000);
        Console.WriteLine("Você anda pelo campo e cutuca uma moita, quando derrepente, um goblin pula e começa uma batalha!");
            Thread.Sleep(3000);
            Goblin goblin = new Goblin(10, 50);
            Thread.Sleep(3000);
        BatalhaService.IniciarBatalha(guerreiro, true, false, goblin, true, false);
        if() BatalhaService.JogadorVencedor{
                        Thread.Sleep(3000);
            Console.WriteLine("Capitão:Parabéns, você venceu a batalha!");
            Console.WriteLine($"{guerreiro.Nome}: Obrigado, Capitão! Estou pronto para a próxima batalha!");
            Console.WriteLine("Capitão: Ótimo! Agora vá para a cidade e se prepare para a próxima batalha!");
   
    }
    }
}