using System.Reflection.Metadata.Ecma335;

namespace AkilliHavalimaniBagajYonetimSistemi2;
public class KabinBagaj : Bagaj
{
    public static int kabinBagajSayac = 0;
    public KabinBagaj()
    {
        kabinBagajSayac++;
    }
    public override bool GuvenlikKontrolu()
    {
        if (this.BagajAgirligi < 0)  return false;
        if (this.BagajAgirligi > 12) return false;
        return true;

    }

    public override decimal UcretHesapla()
    {
        if (this.BagajAgirligi > 8)
            return (this.BagajAgirligi - 8) * 200;
        return 0;
    }
}
