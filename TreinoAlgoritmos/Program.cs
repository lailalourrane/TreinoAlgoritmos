using System;

string[] tecnologias = {"C#", "Typescript", "React", "Next.js"};
Console.WriteLine("====Minha Stack Tecnólogica ====");

Console.WriteLine($"Foco principal atual: {tecnologias[0]}");
Console.WriteLine($"Base de front-end: {tecnologias[1]} e {tecnologias[2]}");
Console.WriteLine("\nListando todas as tecnologias: ");

foreach (string tech in tecnologias)
{
    Console.WriteLine($"- {tech}");
}