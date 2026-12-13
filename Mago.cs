class Mago : Personagem
{
    public Mago(string nome, int vida) : base(nome, 100)
    {
    }
    public void Atacar(Personagem alvo, int dano)
    {
        alvo.Vida -= dano;
        Console.WriteLine($"{Nome} atacou {alvo.Nome} com sua Magia, causando {dano} de dano.");
    }
}