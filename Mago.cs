public class Mago : Personagem
{
    public Mago(string nome) : base(nome, 100, 25, 90, 30)
    {
    }
    public override void Atacar(Inimigo alvo)
    {
        var chanceDeAcerto = Random.Shared.Next(100);
        if (chanceDeAcerto < Precisao)
        {
            alvo.Vida -= Dano;
            Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} com sua Magia, causando {Dano} de dano.");
        }
        else
        {
            Console.WriteLine($"{Nome} errou o ataque contra {alvo.GetType().Name}.");
        }
    }
}