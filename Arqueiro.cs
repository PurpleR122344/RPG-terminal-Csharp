public class Arqueiro : Personagem
{
    public Arqueiro(string nome) : base(nome, 80, 30, 90, 25, 35, 25)
    {
    }
    public override void Atacar(Inimigo alvo)
    {
        var chanceDeAcerto = Random.Shared.Next(100);
        if (chanceDeAcerto < Precisao)
        {
            alvo.Vida -= Dano;
            Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} com seu arco, causando {Dano} de dano.");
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
        Console.WriteLine($"{Nome} atirou uma flecha de fogo contra {alvo.GetType().Name}, causando {HabilidadeEspecial} de dano.");
        CooldownEspeciais = CooldownMaximoEspeciais;
        return true;
    }
}