public class Guerreiro : Personagem
{
    public Guerreiro(string nome) : base(nome, 120, 30, 85, 10, 40, 30)
    {
    }
    
    public override void Atacar(Inimigo alvo)
    {
        var chanceDeAcerto = Random.Shared.Next(100);
        if (chanceDeAcerto < Precisao)
        {
            alvo.Vida -= Dano;
            Console.WriteLine($"{Nome} atacou {alvo.GetType().Name} com sua espada, causando {Dano} de dano.");
        }
        else
        {
            Console.WriteLine($"{Nome} errou o ataque contra {alvo.GetType().Name}.");
        }
    }
    public override bool AtaqueEspecial(Inimigo alvo)
    {
        if (CooldownEspeciais > 0)
        {
            Console.WriteLine($"{Nome} não pode usar sua habilidade expecial ainda, faltam {CooldownEspeciais} turnos para recarregar.");
            return false;
        }
        CooldownEspeciais = CooldownMaximoEspeciais;
        var chanceDeAcerto = Random.Shared.Next(100);
        if (chanceDeAcerto < Precisao)
        {
            alvo.Vida -= HabilidadeEspecial;
            Console.WriteLine($"{Nome} usou um ataque rápido contra {alvo.GetType().Name}, causando {HabilidadeEspecial} de dano.");
            return true;
        }
        else
        {
            Console.WriteLine($"{Nome} caiu e errou a habilidade especial contra {alvo.GetType().Name}.");
            return true;
        }
    }
}