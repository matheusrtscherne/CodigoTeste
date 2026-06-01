using BibliotecaClasse;

Aluno alunoSemRA = new("Joao", new DateTime(2000, 10, 2));
var resultadoMatricula = alunoSemRA.RealizarMatricula();
alunoSemRA.Falar();

Aluno alunoComRA = new("Maria", new DateTime(2005, 10, 2), "123456");
var resultadoMatricula2 = alunoComRA.RealizarMatricula();
alunoComRA.Falar();

Professor prof= new("Carlos", new DateTime(1980, 10, 2));
prof.Falar();

List<Pessoa> pessoas = new List<Pessoa>();
pessoas.Add(alunoComRA);
pessoas.Add(prof);

foreach (var pessoa in pessoas)
{
    Console.WriteLine(pessoa.BoasVindas());
}

Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
