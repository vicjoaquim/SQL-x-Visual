using System;
using System.Data.SqlClient;
using System.Globalization;

var connectionString = @"Server=localhost\SQLEXPRESS;Database=Questaoos;Trusted_Connection=True;";

using var conn = new SqlConnection(connectionString);
conn.Open();

// CADASTRO DE ALUNO 
Console.WriteLine(" Cadastrar novo aluno? (s/n)");
string cadastrarAluno = Console.ReadLine();

if (cadastrarAluno != null && (cadastrarAluno.ToLower() == "s" || cadastrarAluno.ToLower() == "sim"))
{
    Console.Write("Nome: ");
    var novoNome = Console.ReadLine();

    Console.Write("Data de Nascimento (ddMMyyyy ou yyyy-MM-dd): ");
    var novaDataStr = Console.ReadLine();
    DateTime dataNascimento;

    if (!DateTime.TryParseExact(novaDataStr, new[] { "ddMMyyyy", "yyyy-MM-dd" },
                                CultureInfo.InvariantCulture, DateTimeStyles.None, out dataNascimento))
    {
        Console.WriteLine(" Formato de data inválido!");
    }
    else if (!string.IsNullOrWhiteSpace(novoNome))
    {
        var cmdInsert = new SqlCommand(
            "INSERT INTO Alunos (Nome, DataNascimento) VALUES (@nome, @data)", conn);
        cmdInsert.Parameters.AddWithValue("@nome", novoNome);
        cmdInsert.Parameters.AddWithValue("@data", dataNascimento);

        var linhas = cmdInsert.ExecuteNonQuery();
        Console.WriteLine(linhas > 0 ? " Aluno cadastrado com sucesso!\n" : " Falha ao cadastrar aluno\n");
    }
}

//  1) Lista de alunos e suas notas 
using var cmd1 = new SqlCommand(
    "SELECT Alunos.Nome, Notas.Disciplina, Notas.Nota " +
    "FROM Alunos LEFT JOIN Notas ON Alunos.IdAlunos = Notas.IdAlunos", conn);

using var reader1 = cmd1.ExecuteReader();
Console.WriteLine("\n📋 Alunos e Notas:");
while (reader1.Read())
{
    var nota = reader1["Nota"] != DBNull.Value ? reader1["Nota"].ToString() : "-";
    var disciplina = reader1["Disciplina"] != DBNull.Value ? reader1["Disciplina"].ToString() : "-";
    Console.WriteLine($"{reader1["Nome"]} - {disciplina} - Nota: {nota}");
}
reader1.Close();

// 2) Média da disciplina 
using var cmd2 = new SqlCommand(
    "SELECT AVG(Nota) FROM Notas WHERE Disciplina='Desenvolvimento de sistemas'", conn);
var media = cmd2.ExecuteScalar();
Console.WriteLine($"\n Média da turma em Desenvolvimento de sistemas: {media}");

// 3) Alunos com nota > 7 
using var cmd3 = new SqlCommand(
    "SELECT Nome, Nota FROM Alunos JOIN Notas ON Alunos.IdAlunos = Notas.IdAlunos WHERE Nota > 7", conn);
using var reader3 = cmd3.ExecuteReader();
Console.WriteLine("\n Alunos com nota > 7: ");
while (reader3.Read())
{
    Console.WriteLine($"{reader3["Nome"]} - Nota: {reader3["Nota"]}");
}
reader3.Close();

// 4) Alunos sem notas 
using var cmd4 = new SqlCommand(
    "SELECT Nome FROM Alunos WHERE IdAlunos NOT IN (SELECT IdAlunos FROM Notas)", conn);
using var reader4 = cmd4.ExecuteReader();
Console.WriteLine("\nAlunos sem notas cadastradas:");
while (reader4.Read())
{
    Console.WriteLine(reader4["Nome"]); // Corrigido
}
reader4.Close();

