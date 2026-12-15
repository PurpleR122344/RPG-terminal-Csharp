public class Arqueiro : Personagem
{
    public Arqueiro(string nome) : base(nome, 80, 30, 90, 25)
    {
    }
    public override void Atacar(Inimigo alvo)
    {
        var chanceDeAcerto = Random.Shared.Next(100);
        if (chanceDeAcerto < Precisao)
        {
            alvo.Vida -= Dano;
            Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} com seu arco, causando {Dano} de dano.");
        }
        else
        {
            Console.WriteLine($"{Nome} errou o ataque contra {alvo.GetType().Name}.");
        }
    }
}