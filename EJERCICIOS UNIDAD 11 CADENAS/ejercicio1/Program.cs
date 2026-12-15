using System;

namespace ejercicio1
{
    public class Program
    {
        static void Main(string[] args)
        {
            string contraseña = Console.ReadLine()!;
            string seguridad = NivelSeguridad(contraseña);
            Console.WriteLine($"Nivel de seguridad: {seguridad}");
        }

        public static bool SoloNumeros(string contraseña)
        {
            if (string.IsNullOrEmpty(contraseña)) return false;

            foreach (char c in contraseña)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        public static bool SoloLetras(string contraseña)
        {
            if (string.IsNullOrEmpty(contraseña)) return false;

            foreach (char c in contraseña)
            {
                if (!char.IsLetter(c)) return false;
            }
            return true;
        }

        public static bool ContieneLetras(string contraseña)
        {
            if (string.IsNullOrEmpty(contraseña)) return false;

            foreach (char c in contraseña)
            {
                if (char.IsLetter(c)) return true;
            }
            return false;
        }

        public static bool ContieneNumeros(string contraseña)
        {
            if (string.IsNullOrEmpty(contraseña)) return false;

            foreach (char c in contraseña)
            {
                if (char.IsDigit(c)) return true;
            }
            return false;
        }

        public static bool ContieneEspeciales(string contraseña)
        {
            if (string.IsNullOrEmpty(contraseña)) return false;

            foreach (char c in contraseña)
            {
                if (!char.IsLetterOrDigit(c)) return true;
            }
            return false;
        }

        public static string NivelSeguridad(string contraseña)
        {
            if (string.IsNullOrEmpty(contraseña) || contraseña.Length < 8 || SoloNumeros(contraseña))
            {
                return "Muy débil";
            }

            if (SoloLetras(contraseña)&&contraseña.Length>=8)
            {
                return "Débil";
            }

            if (ContieneLetras(contraseña) && ContieneNumeros(contraseña) && ContieneEspeciales(contraseña)&&contraseña.Length>=8)
            {
                return "Muy fuerte";
            }

            if (ContieneLetras(contraseña) && ContieneNumeros(contraseña)&&contraseña.Length>=8)
            {
                return "Fuerte";
            }

            return "No válida";
        }
    }
}