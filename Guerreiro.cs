public class Guerreiro : Personagem
{
    public Guerreiro(string nome) : base(nome, 120, 30)
    {
    }
    
    public override void Atacar(Inimigo alvo)
    {
        alvo.Vida -= Dano;
        Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} com sua espada, causando {Dano} de dano.");
    }
}