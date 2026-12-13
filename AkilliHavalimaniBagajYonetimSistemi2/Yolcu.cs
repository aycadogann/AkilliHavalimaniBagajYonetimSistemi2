namespace AkilliHavalimaniBagajYonetimSistemi2;
public class Yolcu
{
    
    public string? YolcuNumarasi { get; set; }
    public string? YolcuAdSoyad { get; set; }
    public string? PasaportNumarasi { get; set; }
    public string? UcusNumarasi { get; set; }
    public List<Bagaj> Bagajlar = new List<Bagaj>();

    public Yolcu(string? yolcuNumarasi, string? yolcuAdSoyad, string? pasaportNumarasi, string? ucusNumarasi)
    {
        YolcuNumarasi = yolcuNumarasi;
        YolcuAdSoyad = yolcuAdSoyad;
        PasaportNumarasi = pasaportNumarasi;
        UcusNumarasi = ucusNumarasi;
    }

    public decimal ToplamBagajAgirligi()
    {
        decimal toplam = 0;
        foreach (var item in Bagajlar)
        {
            toplam += item.BagajAgirligi;
        }
        return toplam;
    }

   public void YolcuBilgisiGoster()
    {
        Console.WriteLine("---Yolcu Bilgisi---");
        Console.WriteLine($"\nYolcu  Numarası:{this.YolcuNumarasi}" +
            $"\nYolcu Adı Soyadı: {this.YolcuAdSoyad}" +
            $"\nUçuş Numarası: {this.UcusNumarasi}" +
            $"\nToplam Bagaj: {this.Bagajlar.Count}\nToplam Bagaj Ağırlığı: {ToplamBagajAgirligi()}");
    }
}
