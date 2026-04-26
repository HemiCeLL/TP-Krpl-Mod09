using System;

class Program
{
    static void Main(string[] args)
    {
        CovidConfig config = CovidConfig.Load();

        config.UbahSatuan();

        Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {config.satuan_suhu}: ");

        double suhu;
        while (!double.TryParse(Console.ReadLine(), out suhu))
        {
            Console.Write("Input tidak valid, masukkan angka: ");
        }

        Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");

        int hari;
        while (!int.TryParse(Console.ReadLine(), out hari))
        {
            Console.Write("Input tidak valid, masukkan angka: ");
        }

        bool kondisiSuhu = false;

        if (config.satuan_suhu == "celcius")
            kondisiSuhu = (suhu >= 36.5 && suhu <= 37.5);
        else
            kondisiSuhu = (suhu >= 97.7 && suhu <= 99.5);

        bool kondisiHari = hari < config.batas_hari_deman;

        if (kondisiSuhu && kondisiHari)
            Console.WriteLine(config.pesan_diterima);
        else
            Console.WriteLine(config.pesan_ditolak);
    }
}