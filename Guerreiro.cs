class Guerreiro : Personagem
{
    public Guerreiro(string nome) : base(nome, 120, 30)
    {
    }
    
    public void Atacar(Personagem alvo, int dano)
    {
        alvo.Vida -= dano;
        Console.WriteLine($"{Nome} atacou {alvo.Nome} com sua espada, causando {dano} de dano.");
    }
}