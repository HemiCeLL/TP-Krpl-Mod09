using System;
using System.IO;
using System.Text.Json;

public class CovidConfig
{
    public string satuan_suhu { get; set; }
    public int batas_hari_deman { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }

    public static CovidConfig Load()
    {
        string file = "covid_config.json";

        if (File.Exists(file))
        {
            string json = File.ReadAllText(file);
            CovidConfig config = JsonSerializer.Deserialize<CovidConfig>(json);

            if (config != null)
                return config;
        }

        return new CovidConfig
        {
            satuan_suhu = "celcius",
            batas_hari_deman = 14,
            pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini",
            pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini"
        };
    }

    public void UbahSatuan()
    {
        if (satuan_suhu.ToLower() == "celcius")
            satuan_suhu = "fahrenheit";
        else
            satuan_suhu = "celcius";
    }
}