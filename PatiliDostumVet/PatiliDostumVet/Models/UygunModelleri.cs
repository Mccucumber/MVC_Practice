namespace PatiliDostumVet.Models;

// Bos saati olan veteriner
public class UygunHekimDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; }
    public List<string> Saatler { get; set; }
}

public class HizmetDto
{
    public int Id { get; set; }
    public string Ad { get; set; }
    public string Klinik { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
}
