class Arqueiro : Personagem
{
    public Arqueiro(string nome, int vida) : base(nome, 80)
    {
    }
    public void Atacar(Personagem alvo, int dano)
    {
        alvo.Vida -= dano;
        Console.WriteLine($"{Nome} atacou {alvo.Nome} com seu arco, causando {dano} de dano.");
    }
}