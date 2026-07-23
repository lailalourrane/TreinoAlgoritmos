using System;
using System.Collections.Generic;
using System.Linq; //Necessário para usar o linq!


//Base de dados
List<Pokemon> minhaEquipe = new List<Pokemon>
{
    new Pokemon { Nome = "Cinderece", Tipo = "Fogo", Nivel = 45 },
    new Pokemon { Nome = "Inteleon", Tipo = "Água", Nivel = 42 },
    new Pokemon { Nome = "Corviknight", Tipo = "Voador", Nivel = 40 },
    new Pokemon { Nome = "Arcanine", Tipo = "Fogo", Nivel = 38 },
};

//Usando o linq
var pokemonDeFogo = minhaEquipe.Where(p => p.Tipo == "Fogo").ToList();

Console.WriteLine("Equipe de Fogo");
foreach (var p in pokemonDeFogo)
{
    Console.WriteLine($"- {p.Nome} (Lvl {p.Nivel})");
}

//Pega o primeiro que achar ou retorna nulo
var voador = minhaEquipe.FirstOrDefault(p => p.Tipo == "Voador");

Console.WriteLine("\nBuscando voador: ");
if (voador != null)
{
    Console.WriteLine($"Encontramos o {voador.Nome}!");
}

//Transforma a lista de objetos em uma lista só de strings
var apenasNomes = minhaEquipe.Select (p => p.Nome).ToList();

class Pokemon
{
    public string Nome { get; set; }
    public string Tipo { get; set; }
    public int Nivel { get; set; }
}
