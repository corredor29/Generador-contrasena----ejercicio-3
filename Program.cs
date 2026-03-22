using System;
using System.Text;
class Program
{
    static void Main (string[] arg)
    {
        string Password = GenerarPassword();
        Console.WriteLine("Contrasena segura:");
        Console.WriteLine(Password);
    }
    static string GenerarPassword()
    {
        string Mayus ="ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string Minus ="abcdefghijklmnopqrstuvwxyz";
        string Numeros = "0123456789";
        string Especiales ="!@#$%&*?+=-/";

        string Todos = Mayus + Minus + Numeros + Especiales;
        Random Rand = new Random();
        int Longitud = Rand.Next(15,88);
        StringBuilder Password = new StringBuilder();

        Password.Append(Mayus[Rand.Next(Mayus.Length)]);
        Password.Append(Minus[Rand.Next(Minus.Length)]);
        Password.Append(Numeros[Rand.Next(Numeros.Length)]);
        Password.Append(Especiales[Rand.Next(Especiales.Length)]);
        for (int i = Password.Length; i < Longitud; i ++)
        {
            Password.Append(Todos[Rand.Next(Todos.Length)]);
        }
        char[] Array = Password.ToString().ToCharArray();
        for(int i = 0; i < Array.Length; i ++)
        {
            int j = Rand.Next(Array.Length);
            char temp = Array[i];
            Array[i] = Array[j];
            Array[j]= temp;
        }
        return new string(Array);

    }
}