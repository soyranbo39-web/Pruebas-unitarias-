using System;
using System.Diagnostics.Contracts;

namespace PruebaExamen;

public class Pokemon
{
    private string _nombre;
    public string Nombre
    {
        get { return _nombre; }
        private set { _nombre = value; }
    }

    private TipoPokemon _tipo;
    public TipoPokemon Tipo
    {
        get { return _tipo; }
        private set { _tipo = value; }
    }

    private int _vidaMaxima;
    public int VidaMaxima
    {
        get { return _vidaMaxima; }
        private set 
        {
            if (value <= 0)
            {
                throw new Exception("La vida máxima de un pokemon debe ser mayor a 0.");
            }
            _vidaMaxima = value;
        }
    }

    private int _vidaActual;
    public int VidaActual
    {
        get { return _vidaActual; }
        private set
        {
            if (value > VidaMaxima)
            {
                _vidaActual = VidaMaxima;
                return;
            }
            if (value < 0)
            {
                _vidaActual = 0;
                return;
            }
            _vidaActual = value;
        }
    }

    private EstatusDeCondicion? _estatus;
    public EstatusDeCondicion? Estatus
    {
        get { return _estatus; }
        set { _estatus = value; }
    }

    public Pokemon(string nombre, TipoPokemon tipo, int vidaMaxima)
    {
        Nombre = nombre;
        Tipo = tipo;
        VidaMaxima = vidaMaxima;
        VidaActual = vidaMaxima;
        Estatus = null;
    }

    public void RecibirDaño(int cantidadDeDaño)
    {
        VidaActual -= cantidadDeDaño;
        if (VidaActual == 0)
        {
            Console.WriteLine($"{Nombre} se ha debilitado.");
        }
    }

    public void Sanar(int cantidadSanada)
    {
        VidaActual += cantidadSanada;
    }

    public void AplicarEstatus(EstatusDeCondicion nuevoEstatus)
    {
        if(Estatus is not null)
        {
            Console.WriteLine("Un pokemon solo puede tener una condición de estatus a la vez.");
            return;
        }
        Estatus = nuevoEstatus;
    }
    public void LimpiarEstatus()
    {
        Estatus = null;
    }
}

public class PokemonCapturable : Pokemon
{
    private int _tasaBaseDeCaptura;
    protected int TasaBaseDeCaptura
    {
        get { return _tasaBaseDeCaptura; }
        set 
        {
            if (value < 1 || value > 255)
            {
                throw new Exception("La tasa base de captura debe ser entre 1 y 255.");
            }
            _tasaBaseDeCaptura = value;
        }
    }

    public virtual int TasaDeCaptura
    {
        get 
        {
            int desviacion = new Random().Next(1, 11);
            return TasaBaseDeCaptura - desviacion;
        }
    }

    public PokemonCapturable(string nombre, TipoPokemon tipo, int vidaMaxima, int tasaDeCaptura)
    :base(nombre, tipo, vidaMaxima){
        TasaBaseDeCaptura = tasaDeCaptura;
    }
}

public class PokemonCapturableComplejo : PokemonCapturable
{
    public override int TasaDeCaptura
    {
        get
        {
            //Necesitamos castear la división a double para asegurarnos de que si hay decimalesel resultado no sea 0 siempre.
            //Luego de multiplicar por la tasa de captura podemos convertir a entero que es lo que necesitabamos.
            var tasa = (int)Math.Round(((3 * VidaMaxima - 2 * VidaActual) / (double)(3 * VidaMaxima) * TasaBaseDeCaptura));
            Console.WriteLine($"Tasa de captura = (3*{VidaMaxima}-2*{VidaActual})/(3*{VidaMaxima})*{TasaBaseDeCaptura} : {tasa}");
            return tasa;
        }
    }

    public PokemonCapturableComplejo(string nombre, TipoPokemon tipo, int vidaMaxima, int tasaDeCaptura)
    : base(nombre, tipo, vidaMaxima, tasaDeCaptura){}
}
