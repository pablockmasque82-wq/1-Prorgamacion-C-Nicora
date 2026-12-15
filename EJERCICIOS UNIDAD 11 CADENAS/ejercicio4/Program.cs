using System;
using System.Text;

namespace ejercicio4
{
   public class Program
{
    public static string EliminaLetras(string cadena)
    {
        if (string.IsNullOrEmpty(cadena))
            return "";

        StringBuilder resultado = new StringBuilder();

        resultado.Append(cadena[0]);

        for (int i = 1; i < cadena.Length; i++)
        {
            if (!(char.IsLetter(cadena[i]) &&
                  char.IsLetter(cadena[i - 1]) &&
                  char.ToLower(cadena[i]) == char.ToLower(cadena[i - 1])))
            {
                resultado.Append(cadena[i]);
            }
        }

        return resultado.ToString();
    }

    public static string TraduceOnomatopeyas(string cadena)
    {
        cadena = cadena.Replace("jaja", "😂");
        cadena = cadena.Replace("jeje", "😄");
        cadena = cadena.Replace("jiji", "😆");
        cadena = cadena.Replace("jojo", "🤣");

        return cadena;
    }

    public static string SustituyeNumeros(string cadena)
    {
        StringBuilder resultado = new StringBuilder();

        foreach (char caracter in cadena)
        {
            switch (caracter)
            {
                case '0': resultado.Append("cero"); break;
                case '1': resultado.Append("uno"); break;
                case '2': resultado.Append("dos"); break;
                case '3': resultado.Append("tres"); break;
                case '4': resultado.Append("cuatro"); break;
                case '5': resultado.Append("cinco"); break;
                case '6': resultado.Append("seis"); break;
                case '7': resultado.Append("siete"); break;
                case '8': resultado.Append("ocho"); break;
                case '9': resultado.Append("nueve"); break;

                default:
                    resultado.Append(caracter);
                    break;
            }
        }

        return resultado.ToString();
    }

    public static string TraducirTiko(string cadena)
    {
        if (string.IsNullOrEmpty(cadena))
            return "";

        cadena = EliminaLetras(cadena);
        cadena = TraduceOnomatopeyas(cadena);
        cadena = SustituyeNumeros(cadena);

        return cadena;
    }

    static void Main()
    {
        Console.Write("Introduce una frase: ");
        string frase = Console.ReadLine()!;

        Console.WriteLine("Tiko extendido: " + TraducirTiko(frase));
    }
}}