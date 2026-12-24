public class Dragao : Inimigo
{
        public Dragao() : base(100, 50)
    {
        
    }
    public override void Atacar(Personagem alvo)
    {
        var chanceDeAcerto = Random.Shared.Next(100);
        if (chanceDeAcerto < alvo.Esquiva)
        {
            Console.WriteLine($"O dragão errou o ataque contra {alvo.Nome}.");
            return;
        }
        alvo.Vida -= Dano;
        Console.WriteLine($"O dragão atacou {alvo.Nome} com uma rajada de fogo! causando {Dano} de dano.");
    }

}