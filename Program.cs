namespace PruebaExamen;

class Program
{
    static void Main(string[] args)
    {
        CalculadorDeCaptura calculadoraDeCaptura = new CalculadoraDeCapturaCompleja();
        var pokemons = GenerarPokemon();
        var pokebolas = GenerarPokebolas(calculadoraDeCaptura);
        ProbarCapturas(pokemons, pokebolas);
    }

    public static List<Pokemon> GenerarPokemon()
    {
        var pokemons = new List<Pokemon>
        {
            new PokemonCapturableComplejo("Suicune", TipoPokemon.Agua, 200, 3),
            new PokemonCapturableComplejo("Chimchar", TipoPokemon.Fuego, 50, 45),
            new PokemonCapturableComplejo("Starly", TipoPokemon.Volador, 40, 255)
        };
        var suicune = pokemons[0];
        suicune.RecibirDaño(suicune.VidaMaxima - 1);
        suicune.AplicarEstatus(EstatusDeCondicion.Dormido);
        return pokemons;
    }

    public static List<Pokebola> GenerarPokebolas(CalculadorDeCaptura calculadorDeCaptura)
    {
        return new List<Pokebola>
        {
            new Pokebola(calculadorDeCaptura),
            new PokebolaCuradora(calculadorDeCaptura),
            new PokebolaCuradora(calculadorDeCaptura),
            new PokebolaMalla(calculadorDeCaptura)
        };
    }

    public static void ProbarCapturas(List<Pokemon> pokemons, List<Pokebola> pokebolas)
    {
        foreach(var pokemon in pokemons)
        {
            foreach(var pokebola in pokebolas)
            {
                Console.WriteLine($"Tratando de capturar a {pokemon.Nombre} utilizando una {pokebola.GetType().Name}");
                var pokemonCapturado = pokebola.CapturarPokemon(pokemon);
                if (pokemonCapturado)
                {
                    Console.WriteLine(
                        $"{pokemon.Nombre} ha sido capturado.");
                }
                else
                {
                    Console.WriteLine($"{pokemon.Nombre} ha escapado de la pokebola.");
                }
            }
        }
    }
}

