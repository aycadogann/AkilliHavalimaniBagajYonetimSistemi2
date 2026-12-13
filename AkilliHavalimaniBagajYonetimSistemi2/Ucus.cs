namespace AkilliHavalimaniBagajYonetimSistemi2;
public class Ucus
{
    public Ucus(string ucusNo,string kalkisYeri,string varisYeri,decimal maxBagajKapasitesi)
    {
        UcusNumarasi=ucusNo;
        KalkisNoktasi = kalkisYeri;
        VarisNoktasi=varisYeri;
        MaxBagajKapasitesi = maxBagajKapasitesi;
        MevcutBagajAgirligi = 0;
    }

    private decimal mevcutBagajAgirligi;
    public string? UcusNumarasi { get; set; }
    public string? KalkisNoktasi { get; set; }
    public string? VarisNoktasi { get; set; }
    public decimal MaxBagajKapasitesi { get; set; }
    public bool UcusDurumu { get; set; }
    public List<Bagaj>? YuklenenBagajlar =new List<Bagaj>();
    public decimal MevcutBagajAgirligi
    {
        get => mevcutBagajAgirligi;
        set
        {
            if (value < 0)
            {
                mevcutBagajAgirligi = 0;
                throw new ArgumentOutOfRangeException("Bagaj ağırlığı negatif olamaz!");
            }
            else if (value > this.MaxBagajKapasitesi)
            {
                throw new ArgumentOutOfRangeException("Toplam bagaj kapasitesi aşıldı");
            }
            else
                mevcutBagajAgirligi=value;
        }
    }
    
    public void UcusBilgisiGoster()
    {
        Console.WriteLine("---Uçuş Bilgisi---");
        Console.WriteLine($"\nUçuş  Numarası:{this.UcusNumarasi}" +
            $"\nKalkış Yeri: {this.KalkisNoktasi}" +
            $"\nVarış Yeri: {this.VarisNoktasi}" +
            $"\nBagaj Kapasitesi: {this.MaxBagajKapasitesi}" +
            $"\nMevcut Bagaj Ağırlığı: {this.MevcutBagajAgirligi}" +
            $"\nToplam Bagaj: {this.YuklenenBagajlar?.Count}");
    }
}
