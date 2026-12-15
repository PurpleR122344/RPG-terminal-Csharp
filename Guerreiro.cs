public class Guerreiro : Personagem
{
    public Guerreiro(string nome) : base(nome, 120, 30, 85, 10)
    {
    }
    
    public override void Atacar(Inimigo alvo)
    {
        var chanceDeAcerto = Random.Shared.Next(100);
        if (chanceDeAcerto < Precisao)
        {
            alvo.Vida -= Dano;
            Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} com sua espada, causando {Dano} de dano.");
        }
        else
        {
            Console.WriteLine($"{Nome} errou o ataque contra {alvo.GetType().Name}.");
        }
    }
}