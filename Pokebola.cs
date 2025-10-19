using System;
using System.Linq.Expressions;
using System.Timers;

namespace PruebaExamen;

public class Pokebola
{
    private int _multiplicadorDeCaptura;
    public int MultiplicadorDeCaptura
    {
        get { return _multiplicadorDeCaptura; }
        protected set 
        {
            if (value < 1)
            {
                throw new Exception("El multiplicador de captura debe ser mayor o igual a 1.");
            }
            _multiplicadorDeCaptura = value;
        }
    }

    private CalculadorDeCaptura _calculadoraDeCaptura;
    private CalculadorDeCaptura CalculadorDeCaptura
    {
        get { return _calculadoraDeCaptura; }
        set 
        {
            if (value == null)
            {
                throw new Exception("Una pokebola siempre debe poseer una calculadora de captura.");
            }
            _calculadoraDeCaptura = value;
        }
    }

    public Pokebola(CalculadorDeCaptura calculadoraDeCaptura)
    {
        CalculadorDeCaptura = calculadoraDeCaptura;
        MultiplicadorDeCaptura = 1;
    }

    public virtual bool CapturarPokemon(Pokemon pokemon)
    {
        if (pokemon is not PokemonCapturable)
        {
            Console.WriteLine("El pokemon no puede ser capturado.");
            return false;
        }
        var pokemonCapturable = pokemon as PokemonCapturable;
        var valorDeCaptura = new Random().Next(1, 256);
        var probabilidadDeCaptura = CalculadorDeCaptura.CalcularProbabilidadDeCaptura(pokemonCapturable, this);
        Console.WriteLine($"Valor de captura: {valorDeCaptura}. Probabilidad de captura: {probabilidadDeCaptura}");
        return valorDeCaptura <= probabilidadDeCaptura;
    }
}

public class PokebolaCuradora : Pokebola
{
    public PokebolaCuradora(CalculadorDeCaptura calculadoradeCaptura):
    base(calculadoradeCaptura)
    {}

    public override bool CapturarPokemon(Pokemon pokemon)
    {
        var pokemonCapturado = base.CapturarPokemon(pokemon);
        if (pokemonCapturado)
        {
            pokemon.Sanar(pokemon.VidaMaxima);
        }
        return pokemonCapturado;
    }
}

public class PokebolaMalla : Pokebola
{
    public PokebolaMalla(CalculadorDeCaptura calculadoraDeCaptura):
    base(calculadoraDeCaptura){}

    public override bool CapturarPokemon(Pokemon pokemon)
    {
        if(pokemon.Tipo == TipoPokemon.Agua)
        {
            MultiplicadorDeCaptura = 3;
        }
        return base.CapturarPokemon(pokemon);
    }
}
