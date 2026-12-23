namespace PatiliDostumVet.Models;

public class HizmetRaporDto
{
    public string Hizmet { get; set; }
    public int RandevuSayisi { get; set; }
    public decimal Ciro { get; set; }
}

public class RandevuBilgiDto
{
    public int Id { get; set; }
    public string HayvanAdi { get; set; }
    public string Hizmet { get; set; }
    public string Veteriner { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public string Durum { get; set; }
    public decimal Ucret { get; set; }
}
