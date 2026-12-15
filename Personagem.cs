public class Personagem
{
    public int Vida { get; set; }
    public int Dano { get; set; } = 25;
    public string Nome { get; set; } = "";
    public Personagem(string nome, int vida, int dano)
    {
        Nome = nome;
        Vida = vida;
        Dano = dano;
    }
    public virtual void Atacar(Inimigo alvo)
    {
        alvo.Vida -= Dano;
        Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} causando {Dano} de dano.");
    }
    public void Curar(int quantidade)
    {
        Console.WriteLine($"{Nome} se curou em {quantidade} pontos de vida.");
        Vida += quantidade;
    }


}