using System;

string senhaCorreta = "admin123";

Console.Write("Digite a senha: ");
string tentativa = Console.ReadLine();

while (tentativa != senhaCorreta)
{
    Console.Write("Senha incorreta, tente novamente: ");
    tentativa = Console.ReadLine();
}

Console.WriteLine("===============");
Console.WriteLine("Acesso Liberado!");