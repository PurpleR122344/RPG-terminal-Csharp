class Mago : Personagem
{
    public Mago(string nome) : base(nome, 100, 25)
    {
    }
    public void Atacar(Personagem alvo, int dano)
    {
        alvo.Vida -= dano;
        Console.WriteLine($"{Nome} atacou {alvo.Nome} com sua Magia, causando {dano} de dano.");
    }
}