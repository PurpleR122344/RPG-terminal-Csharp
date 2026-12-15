public class Personagem
{
    public int Vida { get; set; }
    public int Dano { get; set; }
    public string Nome { get; set; } = "";
    public int VidaMaxima { get; }
    public Personagem(string nome, int vida, int dano)
    {
        Nome = nome;
        Vida = vida;
        Dano = dano;
        VidaMaxima = vida;
    }
    public virtual void Atacar(Inimigo alvo)
    {
        alvo.Vida -= Dano;
        Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} causando {Dano} de dano.");
    }
    public void Curar(int quantidade)
    {
        else if (Vida >= VidaMaxima)
        {
            Console.WriteLine($"{Nome} já está com a vida cheia.");
            return;
        }
        if (Vida + quantidade > VidaMaxima)
        {
            quantidade = VidaMaxima - Vida;
        }
        
            Console.WriteLine($"{Nome} se curou em {quantidade} pontos de vida.");
            Vida += quantidade;
        }
        
        
    }


