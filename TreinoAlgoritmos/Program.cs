using System;
using System.Collections.Generic;
using System.Linq; //Necessário para usar o linq!

List<PokemonCapturado> inventario = new List<PokemonCapturado>
{
    new PokemonCapturado { Nome = "Pikachu", Tipo = "Eletrico", Nivel = 15, Brilhante = false },
    new PokemonCapturado { Nome = "Charizard", Tipo = "Fogo", Nivel = 55, Brilhante = true },
    new PokemonCapturado { Nome = "Vulpix", Tipo = "Fogo", Nivel = 20, Brilhante = false },
    new PokemonCapturado { Nome = "Gyarados", Tipo = "Água", Nivel = 40, Brilhante = true },
};

Console.WriteLine("=== Processando inventario ===");

var eletrico = inventario.FirstOrDefault(p => p.Tipo == "Eletrico");
if (eletrico != null)
{
    Console.WriteLine($"\n1. Encontramos um elétrico: {eletrico.Nome}");
}

var pokemonsBrilhantes = inventario.Where(p => p.Brilhante == true).ToList();
Console.WriteLine("\n2. Meus pokemons brilhantes");
foreach (var p in pokemonsBrilhantes)
{
    Console.WriteLine($"- {p.Nome}");
}

var nomesFortes = inventario.Where(p => p.Nivel > 30).Select(p => p.Nome).ToList();
Console.WriteLine("\n3. Nomes dos pokemons fortes (Lvl > 30): ");
foreach (var nome in nomesFortes)
{
    Console.WriteLine($" - {nome}");
}

class PokemonCapturado
{
    public string Nome { get; set; }
    public string Tipo { get; set; }
    public int Nivel { get; set; }
    public bool Brilhante { get; set; }
}