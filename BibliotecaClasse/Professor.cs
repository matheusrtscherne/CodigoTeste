using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaClasse;

public class Professor : Pessoa
{
    public Professor(string nome, DateTime dataNascimento) :
        base(nome, dataNascimento)
    { }

    public string? RegistroProfessor { get; private set; }

    public override string BoasVindas()
    {
        return "Professor deu Boas vindas!";
    }
}

