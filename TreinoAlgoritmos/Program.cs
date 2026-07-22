using System;

Console.WriteLine("Digite o seu nome: ");
string nome = Console.ReadLine();

Console.WriteLine("Digite as horas de estudo diárias pretendidas: ");
int horasDia = int.Parse(Console.ReadLine());

Console.WriteLine("Digite a sua meta de salário mensal em dolar (ex: 4000): ");
decimal metaSalario = decimal.Parse(Console.ReadLine());

int totalHorasAno = horasDia * 365;

Console.WriteLine("\n ==============================================");
Console.WriteLine($"Desenvolvedor(a): {nome}");
Console.WriteLine($"Meta Salarial: ${metaSalario:N2} USD/mês");
Console.WriteLine($"Estimativa de dedicação: {totalHorasAno} horas de estudo no ano");
