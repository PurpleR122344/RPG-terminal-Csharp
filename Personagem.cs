public class Personagem
{
    public int Vida { get; set; }
    public int Dano { get; set; }
    public string Nome { get; set; } = "";
    public int VidaMaxima { get; }
    public int Precisao {get; set;}
    public int Esquiva {get; set;}
    public int HabilidadeEspecial {get; set;}
    public int CooldownEspeciais {get; set;}
    public int CooldownMaximoEspeciais {get;}
    public int Cura{get; set;}
    public int CooldownCura{get; set;}
    public int CooldownMaximoCuras{get;}
    public Personagem(string nome, int vida, int dano, int precisao, int esquiva, int habilidadeEspecial, int cura)
    {
        Nome = nome;
        Vida = vida;
        Dano = dano;
        VidaMaxima = vida;
        Precisao = precisao;
        Esquiva = esquiva;
        HabilidadeEspecial = habilidadeEspecial;
        CooldownMaximoEspeciais = 2;
        CooldownEspeciais = 0;
        Cura = cura;
        CooldownMaximoCuras = 2;
        CooldownCura = 0;
    }
    public virtual bool AtaqueEspecial(Inimigo alvo)
    {
        if (CooldownEspeciais > 0)
        {
            Console.WriteLine($"{Nome} não pode usar sua habilidade expecial ainda, faltam {CooldownEspeciais} turnos para recarregar.");
            return false;
        }
        CooldownEspeciais = CooldownMaximoEspeciais;
        var chanceDeAcerto = new Random();
        if (chanceDeAcerto.Next(100) < Precisao)
        {
            alvo.Vida -= HabilidadeEspecial;
            Console.WriteLine($"{Nome} usou sua habilidade especial contra {alvo.GetType().Name}, causando {HabilidadeEspecial} de dano.");
            return true;
        }
        else
        {
            Console.WriteLine($"{Nome} errou a habilidade especial contra {alvo.GetType().Name}.");
            return true;
        }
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
    public bool Curar()
    {
        int quantidadeCura = Cura;
        if (CooldownCura > 0)
        {
            Console.WriteLine($"{Nome} não pode se curar ainda, faltam {CooldownCura} turnos para recarregar.");
            return false;
        }
        else if (Vida >= VidaMaxima)
        {
            Console.WriteLine($"{Nome} já está com a vida cheia.");
            return false;
        }
        else if (Vida + quantidadeCura > VidaMaxima)
        {
            quantidadeCura = VidaMaxima - Vida;
        }
        
            Console.WriteLine($"{Nome} se curou em {quantidadeCura} pontos de vida.");
            Vida += quantidadeCura;
            CooldownCura = CooldownMaximoCuras;
            return true;
        }
    }


