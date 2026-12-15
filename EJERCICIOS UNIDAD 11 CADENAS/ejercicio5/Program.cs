using System;
using System.Text;

namespace ejercicio5
{

public class Program
{
    public static string PidePalabraAAdivinar()
    {
        string palabra;

        do
        {
            Console.Write("Introduce la palabra a adivinar: ");
            palabra = Console.ReadLine() ?? "";
            palabra = palabra.Trim().ToUpper();
        }
        while (palabra.Length == 0);

        return palabra;
    }

    public static int PideMaximoFallos()
    {
        int maximo;

        do
        {
            Console.Write("Introduce el número máximo de fallos: ");
            int.TryParse(Console.ReadLine(), out maximo);
        }
        while (maximo <= 0);

        return maximo;
    }

    public static bool EstaLetraEnLetras(char letra, string letras)
    {
        for (int i = 0; i < letras.Length; i++)
        {
            if (char.ToUpper(letras[i]) == char.ToUpper(letra))
            {
                return true;
            }
        }

        return false;
    }

    static char PideLetra(
        string palabraParcialmenteAdivinada,
        string letrasFalladas)
    {
        while (true)
        {
            Console.Write("Introduce una letra: ");
            string entrada = Console.ReadLine() ?? "";

            if (entrada.Length != 1 || !char.IsLetter(entrada[0]))
            {
                continue;
            }

            char letra = char.ToUpper(entrada[0]);

            if (EstaLetraEnLetras(letra, palabraParcialmenteAdivinada) ||
                EstaLetraEnLetras(letra, letrasFalladas))
            {
                Console.WriteLine("Esa letra ya se ha introducido.");
                continue;
            }

            return letra;
        }
    }

    public static void MuestraEstadoJuego(
        string palabraParcialmenteAdivinada,
        string letrasFalladas)
    {
        Console.Write("Palabra: ");

        for (int i = 0; i < palabraParcialmenteAdivinada.Length; i++)
        {
            Console.Write(palabraParcialmenteAdivinada[i] + " ");
        }

        Console.WriteLine();
        Console.WriteLine("Fallos: " + letrasFalladas);
    }

    public static void AñadeLetraALetrasPalabraAMostrar(
        string palabraAAdivinar,
        in char letra,
        StringBuilder palabraParcialmenteAdivinada)
    {
        for (int i = 0; i < palabraAAdivinar.Length; i++)
        {
            if (char.ToUpper(palabraAAdivinar[i]) == char.ToUpper(letra))
            {
                palabraParcialmenteAdivinada[i] = char.ToUpper(letra);
            }
        }
    }

    public static void AñadeLetraALetrasFalladas(
        in char letra,
        StringBuilder letrasFalladas)
    {
        letrasFalladas.Append(char.ToUpper(letra));
    }

    public static bool FinDeJuego(
        int numFallos,
        int maxFallos,
        string palabraAAdivinar,
        string palabraParcialmenteAdivinada,
        out string mensajeSiFin)
    {
        if (palabraAAdivinar == palabraParcialmenteAdivinada)
        {
            mensajeSiFin = "ENHORABUENA LO HAS CONSEGUIDO";
            return true;
        }

        if (numFallos >= maxFallos)
        {
            mensajeSiFin = "Lo siento has llegado al máximo de fallos permitido. La palabra a adivinar era: " + palabraAAdivinar;
            return true;
        }

        mensajeSiFin = "";
        return false;
    }

    public static void Jugar(string palabraAAdivinar, int maximoFallos)
    {
        StringBuilder palabraParcialmenteAdivinada = new StringBuilder();
        StringBuilder letrasFalladas = new StringBuilder();

        for (int i = 0; i < palabraAAdivinar.Length; i++)
        {
            palabraParcialmenteAdivinada.Append('_');
        }

        int numFallos = 0;
        string mensajeSiFin;

        while (!FinDeJuego(
            numFallos,
            maximoFallos,
            palabraAAdivinar,
            palabraParcialmenteAdivinada.ToString(),
            out mensajeSiFin))
        {
            MuestraEstadoJuego(
                palabraParcialmenteAdivinada.ToString(),
                letrasFalladas.ToString());

            char letra = PideLetra(
                palabraParcialmenteAdivinada.ToString(),
                letrasFalladas.ToString());

            if (EstaLetraEnLetras(letra, palabraAAdivinar))
            {
                AñadeLetraALetrasPalabraAMostrar(
                    palabraAAdivinar,
                    in letra,
                    palabraParcialmenteAdivinada);
            }
            else
            {
                AñadeLetraALetrasFalladas(
                    in letra,
                    letrasFalladas);

                numFallos++;
            }
        }

        MuestraEstadoJuego(
            palabraParcialmenteAdivinada.ToString(),
            letrasFalladas.ToString());

        Console.WriteLine(mensajeSiFin);

        if (numFallos >= maximoFallos)
        {
            Console.WriteLine("La palabra a adivinar era: " + palabraAAdivinar + ".");
        }
    }

    static void Main()
    {
        string palabra = PidePalabraAAdivinar();
        int maximoFallos = PideMaximoFallos();

        Jugar(palabra, maximoFallos);
    }
}

}