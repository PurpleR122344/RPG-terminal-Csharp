public class Inimigo{
    public int Vida;
    public int Dano;
    
    public Inimigo(int vida, int dano){
        this.Vida = vida;
        this.Dano = dano;
    }
    public virtual void Atacar(Personagem alvo){
        var chanceDeAcerto = new Random();
        if (chanceDeAcerto.Next(100) < alvo.Esquiva)
        {
            Console.WriteLine($"O inimigo errou o ataque contra {alvo.Nome}.");
            return;
        }
        alvo.Vida -= Dano;
        Console.WriteLine($"O inimigo atacou {alvo.Nome} causando {Dano} de dano.");
    }
}