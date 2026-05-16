namespace MatematikaLibraries
{
    public class Operation
    {
        public static int FPB(int input1, int input2)
        {
            // Ini method untuk mencari FBK dari dua input integer
            // Logika nya mencari sisa dari pembagian input1 dengan input2,
            // lalu mengganti input1 dengan input2 dan input2 dengan sisa tersebut, sampai sisa nya 0
            while (input2 != 0)
            {
                int temp = input2;
                input2 = input1 % input2;
                input1 = temp;
            }
            // Return karena input1 sudah menjadi FPB dari kedua input
            return input1;
        }

        public static int KPK(int input1, int input2)
        {
            // Ini method untuk mencari KPK dari dua input integer
            // Karena KPK adalah kelipatan terkecil yang dapat dibagi oleh kedua input,
            // maka kita bisa menggunakan rumus tersebut untuk menghitungnya dengan efisien.
            return (input1 * input2) / FPB(input1, input2);
        }

        public static string Turunan(int[] persamaan)
        {
            // Ini method untuk mencari turunan dari persamaan

            // string turunan untuk menyimpan hasil
            string turunan = "";

            // Logika nya adalah untuk setiap suku dalam persamaan,
            // kita kalikan koefisien dengan pangkatnya dan kurangi pangkatnya dengan 1
            for (int i = 0; i < persamaan.Length; i++)
            {
                int koefisien = persamaan[i];
                int pangkat = persamaan.Length - 1 - i;
                if (koefisien != 0)
                {
                    if (turunan != "" && koefisien > 0 && i != persamaan.Length-1)
                    {
                        turunan += "+";
                    }
                    else if (koefisien < 0)
                    {
                        turunan += "-";
                        koefisien = -koefisien;
                    }
                    if (pangkat > 1)
                    {
                        turunan += $"{koefisien * pangkat}x{pangkat - 1}";
                    }
                    else if (pangkat == 1)
                    {
                        turunan += $"{koefisien * pangkat}";
                    }
                }
            }
            return turunan == "" ? "0" : turunan;
        }

        public static string Integral(int[] persamaan)
        {
            // Ini method untuk mencari integral dari persamaan
            string integral = "";

            // Logika nya adalah untuk setiap suku dalam persamaan,
            // kita bagi koefisien dengan pangkatnya ditambah 1 dan tambahkan pangkatnya dengan 1
            for (int i = 0; i < persamaan.Length; i++)
            {
                int koefisien = persamaan[i];
                int pangkat = persamaan.Length - 1 - i;
                if (koefisien != 0)
                {
                    if (integral != "" && koefisien > 0)
                    {
                        integral += "+";
                    }
                    else if (koefisien < 0)
                    {
                        integral += "-";
                        koefisien = -koefisien;
                    }
                    integral += $"{koefisien / (pangkat + 1)}x{pangkat + 1}";
                }
            }
            return integral == "" ? "C" : integral + " + C";
        }
    }
}
