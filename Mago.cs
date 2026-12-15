public class Mago : Personagem
{
    public Mago(string nome) : base(nome, 100, 25)
    {
    }
    public override void Atacar(Inimigo alvo)
    {
        alvo.Vida -= Dano;
        Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} com sua Magia, causando {Dano} de dano.");
    }
}