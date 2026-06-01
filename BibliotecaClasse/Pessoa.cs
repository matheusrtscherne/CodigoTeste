namespace BibliotecaClasse;

public abstract class Pessoa
{
    public Pessoa(string nome, DateTime dataNascimento)
    {
        Nome = nome;
        DataNascimento = dataNascimento;
    }
    public string Nome { get; private set; } = string.Empty;
    public DateTime DataNascimento { get; private set; }
    public int Idade { get; private set; }

    public string Apelido { get; private set; } = string.Empty;
    public virtual string Falar()
    {
        CalcularIdade();
        var idadeValida = ValidarIdade();
        if(idadeValida)
            return $"Olá, meu nome é {Nome}, tenho {Idade} anos,sou maior de idade e me chamam por {Apelido}.";
        return $"Olá, meu nome é {Nome}, tenho {Idade} anos, sou menor de idade e me chamam por {Apelido}.";
    }
    public void AdicionarApelido(string apelido)
    {
        var temApelido = !string.IsNullOrEmpty(apelido);
        if (!temApelido)
            throw new Exception("É obrigado informar um valor.");

        Apelido = apelido;
    }

    protected void CalcularIdade()
    {
        Idade = DateTime.Now.Year - DataNascimento.Year;
    }

    private bool ValidarIdade()
    {
        if (Idade >= 18)
            return true;
        return false;
    }

    public abstract string BoasVindas();
}
