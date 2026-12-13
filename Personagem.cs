class Personagem{
    public int Vida { get; set; }
    public int Dano { get; set; } = 25;
    public string Nome { get; set; } = "";
        public Personagem(string nome, int vida){
        Nome = nome;
        Vida = vida;
    }
    public void atacar(Inimigo alvo)
{
    alvo.Vida -= Dano;
    Console.WriteLine(
        $"{Nome} atacou {alvo.GetType().Name} causando {Dano} de dano.");
}
    public void curar(int quantidade){
        Vida += quantidade;
    }

    
}