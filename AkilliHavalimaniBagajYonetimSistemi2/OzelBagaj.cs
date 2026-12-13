namespace AkilliHavalimaniBagajYonetimSistemi2;
public class OzelBagaj : Bagaj
{
    public static int ozelBagajSayac = 0;
    public OzelBagaj()
    {
        ozelBagajSayac++;
    }
    public override bool GuvenlikKontrolu()
    {
        return true;
    }

    public override decimal UcretHesapla()
    {
        return 750 + this.BagajAgirligi * 50;
    }
}
