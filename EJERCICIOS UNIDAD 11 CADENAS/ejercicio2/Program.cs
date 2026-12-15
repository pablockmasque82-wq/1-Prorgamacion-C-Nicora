using System;
using System.Data.Common;
using System.Text;

namespace ejercicio2
{
    public class Program
    {
        //TODO: Implementar los métodos necesarios
        static void Main(string[] args)
        {
            Console.Write("Introduce una frase: ");
            string frase=Console.ReadLine()!;
           bool palindromo= EsPalindroma(frase);

           if (palindromo)
            {
                Console.WriteLine("Es palíndroma");
            }
            else
            {
                Console.WriteLine("No es palíndroma");
            }
        }


        public static bool EsPalindroma(string frase)
        {
           
      string fraseAdaptada=frase.Replace(" ","").Replace(".","").Replace(",","").Replace("á","a").ToUpper();
       bool palindoromo =default;
        

            for(int i=0;i<fraseAdaptada.Length;i++)
            {
               palindoromo=fraseAdaptada[i]==fraseAdaptada[fraseAdaptada.Length-(i+1)];
            }
            return palindoromo;

        }

    }
}