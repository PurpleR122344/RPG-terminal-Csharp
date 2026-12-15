public class Arqueiro : Personagem
{
    public Arqueiro(string nome) : base(nome, 80, 30)
    {
    }
    public override void Atacar(Inimigo alvo)
    {
        alvo.Vida -= Dano;
        Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} com seu arco, causando {Dano} de dano.");
    }
}