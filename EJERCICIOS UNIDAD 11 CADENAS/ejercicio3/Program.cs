using System;
using System.Text;

namespace ejercicio3
{
    public class Program
    {
        //TODO: Implementar los métodos necesarios
        static void Main(string[] args)
        {
        Console.Write("Introduce una cadena: ");
        string cadena = Console.ReadLine()!;

        string normalizada = Normaliza(cadena);

        Console.WriteLine("Normalizada: " + normalizada);        
        }


        public static string Normaliza(string cadena)
        {
        if (string.IsNullOrEmpty(cadena))
        {
            return "";
        }

        StringBuilder resultado = new StringBuilder();

        foreach (char letra in cadena)
        {
            char caracter = char.ToLower(letra);

            switch (caracter)
            {
                case 'á':
                case 'à':
                case 'ä':
                case 'â':
                    caracter = 'a';
                    break;

                case 'é':
                case 'è':
                case 'ë':
                case 'ê':
                    caracter = 'e';
                    break;

                case 'í':
                case 'ì':
                case 'ï':
                case 'î':
                    caracter = 'i';
                    break;

                case 'ó':
                case 'ò':
                case 'ö':
                case 'ô':
                    caracter = 'o';
                    break;

                case 'ú':
                case 'ù':
                case 'ü':
                case 'û':
                    caracter = 'u';
                    break;
            }

            if (caracter >= 'a' && caracter <= 'z')
            {
                resultado.Append(caracter);
            }
        }

        return resultado.ToString();
    

        }

    }
}