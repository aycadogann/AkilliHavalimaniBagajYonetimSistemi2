namespace AkilliHavalimaniBagajYonetimSistemi2;

public abstract class Bagaj
{
    private static int sayac = 0;
    public Bagaj()
    {
        sayac++;
        BagajTakipNumarasi = "BGJ-" + sayac.ToString();
    }

    private decimal bagajAgirligi;
    public readonly string BagajTakipNumarasi;
    public string? YolcuNumarasi { get; set; }
    public string? YolcuAdSoyad { get; set; }
    public string? UcusNumarasi { get; set; }
    public string? VarisNoktasi { get; set; }
    public BagajDurumu Durum { get; set; }
    public string? Konum { get; set; }
    public decimal BagajAgirligi
    {
        get => bagajAgirligi;
        set
        {
            //Burayı sor
            if (value <= 0)
                throw new ArgumentOutOfRangeException("Ağırlık 0 veya negatif olamaz!");
            else
                bagajAgirligi = value;
        }
    }

    public abstract decimal UcretHesapla();
    public abstract bool GuvenlikKontrolu();

    public bool DurumGuncelle(BagajDurumu yeniDurum)
    {
        this.Durum = yeniDurum;
        return true;
    }

    public bool KonumGuncelle(string yeniKonum)
    {
        if(string.IsNullOrWhiteSpace(yeniKonum)) return false;
        this.Konum = yeniKonum;
        return true;
    }
    public void BagajBilgisiListele()
    {
        Console.WriteLine("---Bagaj Bilgisi---");
        Console.WriteLine($"\nBagaj Takip Numarası:{this.BagajTakipNumarasi}" +
            $"\nYolcu Numarası: {this.YolcuNumarasi}\nYolcu Adı Soyadı: {this.YolcuAdSoyad}" +
            $"\nUçuş Numarası: {this.UcusNumarasi}\nBagaj Ağırlığı: {this.BagajAgirligi}\n");
    }

}
public enum BagajDurumu { Kayitedildi,KontrolBekliyor, KontroldenGecti, KontroldenGecemedi, UcagaYuklendi ,Transferde,TeslimEdildi,Kayip }