namespace AkilliHavalimaniBagajYonetimSistemi2;

public class Bagaj
{
    public static int sayac = 0;
    public Bagaj()
    {
        sayac++;
        BagajTakipNumarasi="TJK-"+sayac.ToString();
    }

    private decimal bagajAgirligi;
    public readonly string? BagajTakipNumarasi;
    public string? YolcuAdSoyad { get; set; }
    public string? UcusNumarasi { get; set; }
    public string? VarisNoktasi { get; set; }
    public bool BagajDurumu { get; set; }
    public string? Konum { get; set; }
    public decimal BagajAgirligi 
    {
        get => bagajAgirligi; 
        set
        {
            if(value<=0)
                throw new ArgumentOutOfRangeException("Ağırlık 0 veya negatif olamaz!");
            else
                bagajAgirligi = value;
        }
    }
}
