using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaClasse;

public class Aluno : Pessoa
{
    public Aluno(string nome, DateTime dataNascimento) :
        base(nome, dataNascimento)
    { }
    
    public Aluno(string nome, DateTime dataNascimento, string ra) :
        base(nome, dataNascimento)
    {
        RA = ra;
    }

    public string? RA { get; private set; }

    public string RealizarMatricula()
    {
        CalcularIdade();
        
        if (Idade >= 18)
            return "Matricula realizada";
        return "Matricula não realizada, aluno menor de idade.";

    }

    public override string Falar()
    {
        var retornoDaMae = base.Falar();

        return $"Método sobrescrito para aluno - com o retorno da base {retornoDaMae}";
    }
     public override string BoasVindas()
    {
        return "Aluno deu Boas vindas!";
    }

}

