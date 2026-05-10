using System;

namespace AljabarLibraries
{
    public static class Aljabar
    {
        /// Mencari akar-akar real dari persamaan kuadrat ax^2 + bx + c = 0.
        /// Input: {a, b, c}
        public static double[] AkarPersamaanKuadrat(double[] persamaan)
        {
            if (persamaan == null || persamaan.Length != 3)
                throw new ArgumentException("Input harus berisi 3 elemen: {a, b, c}");

            double a = persamaan[0];
            double b = persamaan[1];
            double c = persamaan[2];

            // Validasi: Jika a = 0, ini bukan persamaan kuadrat melainkan linear
            if (a == 0)
                throw new ArithmeticException("Nilai 'a' tidak boleh 0.");

            // Hitung Diskriminan (D = b^2 - 4ac)
            double diskriminan = Math.Pow(b, 2) - (4 * a * c);

            if (diskriminan < 0)
            {
                // Mengembalikan array kosong jika akar imajiner
                return Array.Empty<double>();
            }

            double akarD = Math.Sqrt(diskriminan);
            double x1 = (-b + akarD) / (2 * a);
            double x2 = (-b - akarD) / (2 * a);

            return new double[] { x1, x2 };
        }

        /// Menghitung kuadrat dari persamaan linear (ax + b)^2.
        /// Hasil: a^2x^2 + 2abx + b^2
        /// Input: {a, b}
        public static double[] HasilKuadrat(double[] persamaan)
        {
            if (persamaan == null || persamaan.Length != 2)
                throw new ArgumentException("Input harus berisi 2 elemen: {a, b}");

            double a = persamaan[0];
            double b = persamaan[1];

            // Rumus (ax + b)^2 = (a^2)x^2 + (2ab)x + (b^2)
            double hasilA = Math.Pow(a, 2);
            double hasilB = 2 * a * b;
            double hasilC = Math.Pow(b, 2);

            return new double[] { hasilA, hasilB, hasilC };
        }
    }
}
