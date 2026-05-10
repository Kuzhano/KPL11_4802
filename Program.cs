using System;
using AljabarLibraries;

class Program
{
    static void Main(string[] args)
    {
        // Contoh 1: Akar Persamaan Kuadrat
        double[] inputKuadrat = { 1, -3, -10 };
        double[] akar = Aljabar.AkarPersamaanKuadrat(inputKuadrat);
        
        Console.WriteLine($"Akar: {{{string.Join(", ", akar)}}}");

        // Contoh 2: Hasil Kuadrat Persamaan Linear
        double[] inputLinear = { 2, -3 };
        double[] hasil = Aljabar.HasilKuadrat(inputLinear);
        
        Console.WriteLine($"Hasil: {{{string.Join(", ", hasil)}}}");
    }
}