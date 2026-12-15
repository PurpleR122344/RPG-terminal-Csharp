public class RpgTerminal
{
    private int Vida { get; set; } = 100;
    private string Nome { get; set; } = "";

    public static void Main()
    {
        Console.WriteLine("Ola, Jogador! Bem-Vindo ao RPG do C#!");
        Thread.Sleep(1000);
        Console.WriteLine("Digite o nome do seu personagem:");
        string Nome = Console.ReadLine();
        Console.WriteLine($"Ok entao, {Nome}, vamos começar a historia.");
        Thread.Sleep(2000);
        Console.WriteLine("Voce é  um cidadao desta cidade, mas uma sociedade de monstros estão planejando um ataque.");
        Thread.Sleep(5000);
        Console.WriteLine("O Exercito da cidade esta reunindo moradores e você precisa se alistar.");
        Thread.Sleep(5000);
        Console.WriteLine("Voce deve fazer um treinamento expecial para se tornar um soldado.");
        Thread.Sleep(5000);
        Console.WriteLine("Voce deve escolher entre 3 tipos de treinamento: ");
        Thread.Sleep(5000);
        Console.WriteLine("1. Treinamento Corpo a Corpo");
        Console.WriteLine("2. Treinamento de Pontaria");
        Console.WriteLine("3. Treinamento de Magia");   
        string treinamentoEscolhido = Console.ReadLine();
        switch (treinamentoEscolhido){
            case "1":
                Console.WriteLine("Voce escolheu o Treinamento Corpo a Corpo.");
                Console.WriteLine("VoCê conhece o capitão e o resto dos recrutas.");
                Thread.Sleep(3000);
                Console.WriteLine("O treinamento foi intenso, você fez musculação e treinou com armas de curto alcance, como espadas.");
                Thread.Sleep(3000);
                Console.WriteLine("Agora, o período de treino acabou, e você foi chamado para sua primeira missão...");
                var guerreiro = new Guerreiro(Nome);
                JogoService.JogoGuerreiro(guerreiro);
                break;
            case "2":
                Console.WriteLine("Voce escolheu o Treinamento de Pontaria.");
                break;
            case "3":
                Console.WriteLine("Voce escolheu o Treinamento de Magia.");
                break;
            default:
                Console.WriteLine("Opcao invalida. Por favor, escolha 1, 2 ou 3.");
                break;
        }
    }
}