public class Mago : Personagem
{
    public Mago(string nome) : base(nome, 100, 25, 90, 30, 45, 40)
    {
    }
    public override void Atacar(Inimigo alvo)
    {
        var chanceDeAcerto = Random.Shared.Next(100);
        if (chanceDeAcerto < Precisao)
        {
            alvo.Vida -= Dano;
            Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} com sua Magia, causando {Dano} de dano.");
        }
        else
        {
            Console.WriteLine($"{Nome} errou o ataque contra {alvo.GetType().Name}.");
        }
    }
    public override bool AtaqueEspecial(Inimigo alvo)
    {
        if (CooldownEspeciais <= 0)
        {
            Console.WriteLine($"{Nome} não tem mais habilidades especiais disponíveis.");
            return false;
        }

        alvo.Vida -= HabilidadeEspecial;
        Console.WriteLine($"{Nome} conjurou um feitiço explosivo contra {alvo.GetType().Name}, causando {HabilidadeEspecial} de dano.");
        CooldownEspeciais = CooldownMaximoEspeciais;
        return true;
    }
}