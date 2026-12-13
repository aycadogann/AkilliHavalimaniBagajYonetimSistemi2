using System.Runtime.CompilerServices;

namespace AkilliHavalimaniBagajYonetimSistemi2;
public class StandartBagaj : Bagaj
{
    public static int standartBagajSayac = 0;
    public StandartBagaj()
    {
        standartBagajSayac++;
    }
    public override bool GuvenlikKontrolu()
    {
       return true;
    }

    public override decimal UcretHesapla()
    {
        if (this.BagajAgirligi > 23)
            return (this.BagajAgirligi - 23) * 150;
        else
            return 0;
    }
    
}
