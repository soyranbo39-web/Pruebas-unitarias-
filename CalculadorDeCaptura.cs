using System;

namespace PruebaExamen;

public class CalculadorDeCaptura
{
    public virtual int CalcularProbabilidadDeCaptura(PokemonCapturable pokemon, Pokebola pokebola)
    {
        int probabilidad = pokemon.TasaDeCaptura * pokebola.MultiplicadorDeCaptura;
        Console.WriteLine($"Probabilidad : Tasa de pokemon: {pokemon.TasaDeCaptura} * Multiplicador de pokebola: {pokebola.MultiplicadorDeCaptura} = {probabilidad}");
        return probabilidad > 255 ? 255 : probabilidad;
    }
}

public class CalculadoraDeCapturaCompleja: CalculadorDeCaptura
{
    public override int CalcularProbabilidadDeCaptura(PokemonCapturable pokemon, Pokebola pokebola)
    {
        int probabilidadActual = base.CalcularProbabilidadDeCaptura(pokemon, pokebola);
        int multiplicadorDeEstatus = pokemon.Estatus.HasValue ? (int)pokemon.Estatus.Value : 1;
        Console.WriteLine($"Multiplicador de estatus: {multiplicadorDeEstatus}");
        int nuevaProbabilidad = probabilidadActual * multiplicadorDeEstatus;
        Console.WriteLine($"Probabilidad nueva: Prob.Base:{probabilidadActual}* multiplicador de estatus: {multiplicadorDeEstatus} = nuevaProbabilidad");
        return nuevaProbabilidad > 255 ? 255 : nuevaProbabilidad;
    }
}