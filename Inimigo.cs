public class Inimigo{
    public int Vida;
    public int Dano;
    
    public Inimigo(int vida, int dano){
        this.Vida = vida;
        this.Dano = dano;
    }
    public void Atacar(Personagem alvo){
        alvo.Vida -= Dano;
        Console.WriteLine($"O inimigo atacou {alvo.Nome} causando {Dano} de dano.");
    }
}