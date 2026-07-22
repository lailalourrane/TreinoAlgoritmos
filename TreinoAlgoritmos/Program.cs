using System;

Console.WriteLine("Insira sua primeira nota: ");
double nota1 = double.Parse(Console.ReadLine());
Console.WriteLine("Insira o segunda nota: ");
double nota2 = double.Parse(Console.ReadLine());

double media = (nota1 + nota2) / 2;
Console.WriteLine($"MEDIA = " + media);

if (media >= 7)
{
    Console.WriteLine($"Aprovado com média: {media:N1}");
}
else
{
    Console.WriteLine($"Reprovado com media: {media:N1}");
}
