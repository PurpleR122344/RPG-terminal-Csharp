public class Personagem
{
    public int Vida { get; set; }
    public int Dano { get; set; }
    public string Nome { get; set; } = "";
    public int VidaMaxima { get; }
    public int Precisao {get; set;}
    public int Esquiva {get; set;}
    public Personagem(string nome, int vida, int dano, int precisao, int esquiva)
    {
        Nome = nome;
        Vida = vida;
        Dano = dano;
        VidaMaxima = vida;
        Precisao = precisao;
        Esquiva = esquiva;
    }
    public virtual void Atacar(Inimigo alvo)
    {
        var chanceDeAcerto = new Random();
        if (chanceDeAcerto.Next(100) < Precisao)
        {
            alvo.Vida -= Dano;
            Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} causando {Dano} de dano.");
        }
        else
        {
            Console.WriteLine($"{Nome} errou o ataque contra {alvo.GetType().Name}.");
        }
    }
    public void Curar(int quantidade)
    {
        if (Vida >= VidaMaxima)
        {
            Console.WriteLine($"{Nome} já está com a vida cheia.");
            return;
        }
        else if (Vida + quantidade > VidaMaxima)
        {
            quantidade = VidaMaxima - Vida;
        }
        
            Console.WriteLine($"{Nome} se curou em {quantidade} pontos de vida.");
            Vida += quantidade;
        }
        
        
    }


