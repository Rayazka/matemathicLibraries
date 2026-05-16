using MatematikaLibraries;

class Program
{
    static void Main(string[] args)
    {
        // Ini adalah Main
        // Buat jalanain operasi matematika yang telah dibuat di MatematikaLibraries
        Console.WriteLine("FPB(60, 45)");
        int fpb = Operation.FPB(60, 45);
        Console.WriteLine($"Output:{fpb}\n");

        Console.WriteLine("KPK(12, 8)");
        int kpk= Operation.KPK(12, 8);
        Console.WriteLine($"Output:{kpk}\n");

        int[] persamaan = {1,4,-12,9};
        string turunan = Operation.Turunan(persamaan);
        Console.WriteLine("Turunan(1,4,-21,9)");
        Console.WriteLine($"Output:{turunan}\n");

        int[] persamaanB = {4,6,-12,9};
        string integral = Operation.Integral(persamaanB);
        Console.WriteLine("Integral(4,6,-12,9)");
        Console.WriteLine($"Output:{integral}\n");
    }
}