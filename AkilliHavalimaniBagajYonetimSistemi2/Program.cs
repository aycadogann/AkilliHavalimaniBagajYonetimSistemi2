using AkilliHavalimaniBagajYonetimSistemi2;
using System.Text;

List<Yolcu> yolcular = new List<Yolcu>();
List<Bagaj> bagajlar = new List<Bagaj>();
List<Ucus> ucuslar = new List<Ucus>();
//Dictionary<string, Ucus> ucusBul = new Dictionary<string, Ucus>();
Dictionary<string, Ucus> ucusBul = new Dictionary<string, Ucus>(StringComparer.OrdinalIgnoreCase);
//Dictionary<string, Bagaj> bagajBul = new Dictionary<string, Bagaj>();
Dictionary<string, Bagaj> bagajBul = new Dictionary<string, Bagaj>(StringComparer.OrdinalIgnoreCase);
Queue<Bagaj> guvenlikKuyrugu = new Queue<Bagaj>();
Stack<Bagaj> yuklenenBagajlar = new Stack<Bagaj>();

string secim, bagajsecim;

Yolcu yolcu1 = new Yolcu("12345", "Arzu", "123", "A01");
Yolcu yolcu2 = new Yolcu("6789", "Serhat", "678", "A02");
yolcular.Add(yolcu1);
yolcular.Add(yolcu2);

Ucus ucus1 = new Ucus("A01", "İstanbul", "İzmir", 250)
{
    MevcutBagajAgirligi = 150
};

Ucus ucus2 = new Ucus("A02", "Ankara", "İstanbul", 250)
{
    MevcutBagajAgirligi = 150
};
ucuslar.Add(ucus1);
ucuslar.Add(ucus2);
if (!string.IsNullOrEmpty(ucus1.UcusNumarasi))
    ucusBul.Add(ucus1.UcusNumarasi, ucus1);
if (!string.IsNullOrEmpty(ucus2.UcusNumarasi))
    ucusBul.Add(ucus2.UcusNumarasi, ucus2);

Bagaj bagaj1 = new StandartBagaj() { YolcuNumarasi = "12345", YolcuAdSoyad = "Arzu", UcusNumarasi = "A01", BagajAgirligi = 10, Durum = BagajDurumu.KontrolBekliyor };
Bagaj bagaj2 = new StandartBagaj() { YolcuNumarasi = "12345", YolcuAdSoyad = "Arzu", UcusNumarasi = "A01", BagajAgirligi = 22, Durum = BagajDurumu.KontroldenGecti };
Bagaj bagaj3 = new OzelBagaj() { YolcuNumarasi = "12345", YolcuAdSoyad = "Arzu", UcusNumarasi = "A01", BagajAgirligi = 12, Durum = BagajDurumu.Kayip };
Bagaj bagaj4 = new OzelBagaj() { YolcuNumarasi = "6789", YolcuAdSoyad = "Serhat", UcusNumarasi = "A02", BagajAgirligi = 2, Durum = BagajDurumu.KontrolBekliyor };
Bagaj bagaj5 = new KabinBagaj() { YolcuNumarasi = "6789", YolcuAdSoyad = "Serhat", UcusNumarasi = "A02", BagajAgirligi = 12, Durum = BagajDurumu.UcagaYuklendi };

BagajEkle(bagaj1);
BagajEkle(bagaj2);
BagajEkle(bagaj3);
BagajEkle(bagaj4);
BagajEkle(bagaj5);
ucus1.YuklenenBagajlar?.Add(bagaj1);
ucus1.YuklenenBagajlar?.Add(bagaj2);
ucus1.YuklenenBagajlar?.Add(bagaj3);
ucus2.YuklenenBagajlar?.Add(bagaj4);
ucus2.YuklenenBagajlar?.Add(bagaj5);
guvenlikKuyrugu.Enqueue(bagaj1);
guvenlikKuyrugu.Enqueue(bagaj4);



Console.WriteLine(new string('=', 45));
Console.WriteLine("     HAVALİMANI BAGAJ YÖNETİM SİSTEMİ");
Console.WriteLine(new string('=', 45));
do
{
    Console.WriteLine("\n1. Yolcu kaydet");
    Console.WriteLine("2. Uçuş oluştur");
    Console.WriteLine("3. Bagaj kaydet");
    Console.WriteLine("4. Güvenlik kontrolü yap");
    Console.WriteLine("5. Güvenlik kuyruğunu görüntüle");
    Console.WriteLine("6. Uçağa bagaj yükle");
    Console.WriteLine("7. Son bagaj yüklemesini geri al");
    Console.WriteLine("8. Bagaj transfer et");
    Console.WriteLine("9. Bagaj teslim et");
    Console.WriteLine("10. Kayıp bagaj bildir");
    Console.WriteLine("11. Kayıp bagajları listele");
    Console.WriteLine("12. Bagaj sorgula");
    Console.WriteLine("13. Yolcu bilgilerini görüntüle");
    Console.WriteLine("14. Uçuş bilgilerini görüntüle");
    Console.WriteLine("15. Tüm bagajları listele");
    Console.WriteLine("16. İstatistik ve raporlar");
    Console.WriteLine("0. Çıkış");
    Console.Write("\nSeçiminiz: ");
    secim = Console.ReadLine() ?? "0";

    switch (secim)
    {
        case "0":
            Console.WriteLine("Çıkış yapılıyor...");
            break;
        case "1":
            {
                Console.Write("Yolcu adını ve soyadını giriniz: ");
                string adSoyad = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Yolcu numarasını giriniz: ");
                string yolcuNo = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Pasaport numarasını giriniz: ");
                string pasaportNo = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Uçuş numarasını giriniz: ");
                string ucusNo = Console.ReadLine()?.Trim() ?? "";
                Yolcu yolcu = new Yolcu(yolcuNo, adSoyad, pasaportNo, ucusNo);
                if (YolcuEkle(yolcu))
                {
                    do
                    {
                        Console.Write("Bagaj eklemek ister misiniz? (e/h): ");
                        bagajsecim = Console.ReadLine()?.Trim() ?? "";

                        if (bagajsecim.ToUpper() == "E")
                        {
                            Console.Write("Bagaj türünü giriniz (1-Standart Bagaj 2-Kabin Bagajı 3-Özel Bagajı): ");
                            string tur = Console.ReadLine() ?? "";
                            Console.Write("Bagaj Ağırlığını giriniz:");
                            if (!decimal.TryParse(Console.ReadLine(), out decimal yeniAgirlik))
                            {
                                Console.WriteLine("Geçersiz bagaj ağırlığı");
                                continue;
                            }
                            Bagaj bagaj;
                            if (tur == "1")
                            {
                                bagaj = new StandartBagaj();
                            }
                            else if (tur == "2")
                            {
                                bagaj = new KabinBagaj();
                            }
                            else if (tur == "3")
                            {
                                bagaj = new OzelBagaj();
                            }
                            else
                            {
                                Console.WriteLine("Geçersiz tür!");
                                continue;
                            }

                            bagaj.BagajAgirligi = yeniAgirlik;
                            bagaj.YolcuAdSoyad = adSoyad;
                            bagaj.YolcuNumarasi = yolcuNo;
                            bagaj.UcusNumarasi = ucusNo;
                            if (ucusBul.TryGetValue(bagaj.UcusNumarasi, out Ucus? ucus))
                                bagaj.VarisNoktasi = ucus.VarisNoktasi;
                            decimal sonuc = bagaj.UcretHesapla();
                            if (BagajEkle(bagaj))
                            {
                                Console.WriteLine("Bagaj başarılı bir şekilde eklendi");
                                Console.WriteLine($"Bagaj ücreti: {sonuc:N2} TL");
                            }
                            else
                                Console.WriteLine("Bagaj eklenemedi");
                        }
                        else if (bagajsecim.ToUpper() == "H")
                        {
                            Console.WriteLine("Bagaj eklenmedi. Yolcu kaydı tamamlandı.");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Geçerli bir seçim giriniz");
                        }
                    }
                    while (bagajsecim.ToUpper() != "H");
                }
            }
            break;
        case "2":
            {
                Console.Write("Uçuş numarasını giriniz: ");
                string ucusNo = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Kalkış yerini giriniz: ");
                string kalkisNoktasi = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Varış yerini giriniz: ");
                string varisNoktasi = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Bagaj kapastiesini giriniz: ");
                if (!decimal.TryParse(Console.ReadLine()?.Trim(), out decimal bagajKapasitesi))
                {
                    Console.WriteLine("Geçersiz bagaj kapasitesi");
                    break;
                }
                Ucus ucus = new Ucus(ucusNo, kalkisNoktasi, varisNoktasi, bagajKapasitesi);

                if (UcusEkle(ucus))
                    Console.WriteLine("Uçuş başarılı bir şekilde oluşturuldu.");
            }
            break;
        case "3":
            {
                Console.Write("Yolcu numarasını giriniz:");
                string yolcuNo = Console.ReadLine()?.Trim() ?? "";
                if (!YolcuKontrol(yolcuNo))
                {
                    Console.WriteLine("Geçersiz yolcu numarası");
                    break;
                }
                Console.Write("Uçuş Numarasını giriniz:");
                string ucusNo = (Console.ReadLine()?.Trim()) ?? "";
                if (!ucusBul.ContainsKey(ucusNo.ToUpper()))
                {
                    Console.WriteLine("Geçersiz uçuş numarası");
                    break;
                }
                do
                {
                    Console.Write("Bagaj eklemek ister misiniz? (e/h): ");
                    bagajsecim = Console.ReadLine()?.Trim() ?? "";

                    if (bagajsecim.ToUpper() == "E")
                    {
                        Console.Write("Bagaj türünü giriniz (1-Standart Bagaj 2-Kabin Bagajı 3-Özel Bagajı): ");
                        string tur = Console.ReadLine() ?? "";
                        Console.Write("Bagaj Ağırlığını giriniz:");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal yeniagirlik))
                        {
                            Console.WriteLine("Geçersiz bagaj ağırlığı");
                            continue;
                        }
                        Bagaj bagaj;
                        if (tur == "1")
                        {
                            bagaj = new StandartBagaj();
                        }
                        else if (tur == "2")
                        {
                            bagaj = new KabinBagaj();
                        }
                        else if (tur == "3")
                        {
                            bagaj = new OzelBagaj();
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz tür!");
                            continue;
                        }

                        bagaj.BagajAgirligi = yeniagirlik;
                        bagaj.YolcuNumarasi = yolcuNo;
                        bagaj.UcusNumarasi = ucusNo;
                        foreach (var item in yolcular)
                        {
                            if (bagaj.YolcuNumarasi == item.YolcuNumarasi)
                                bagaj.YolcuAdSoyad = item.YolcuAdSoyad;
                        }
                        if (ucusBul.TryGetValue(bagaj.UcusNumarasi, out Ucus? ucus))
                            bagaj.VarisNoktasi = ucus.VarisNoktasi;
                        decimal sonuc = bagaj.UcretHesapla();
                        if (BagajEkle(bagaj))
                        {
                            Console.WriteLine("Bagaj başarılı bir şekilde eklendi");
                            Console.WriteLine($"Bagaj ücreti: {sonuc:N2}TL");
                        }
                        else
                            Console.WriteLine("Bagaj eklenemedi");
                    }
                    else if (bagajsecim.ToUpper() == "H")
                    {
                        Console.WriteLine("Bagaj eklenmedi. Uçuş kaydı tamamlandı.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Geçerli bir seçim giriniz");
                    }
                }
                while (bagajsecim.ToUpper() != "H");
            }
            break;
        case "4":
            {
                if (guvenlikKuyrugu.Count == 0)
                {
                    Console.WriteLine("Güvenlik kontrolünde bekleyen bagaj yok");
                    break;
                }
                Bagaj siradakiBagaj = guvenlikKuyrugu.Peek();
                guvenlikKuyrugu.Dequeue();
                if (siradakiBagaj.GuvenlikKontrolu())
                {
                    siradakiBagaj.DurumGuncelle(BagajDurumu.KontroldenGecti);
                    Console.WriteLine($"{siradakiBagaj.BagajTakipNumarasi} güvenlik kontrolünden geçti.");
                    break;
                }
                else
                {
                    siradakiBagaj.DurumGuncelle(BagajDurumu.KontroldenGecemedi);
                    Console.WriteLine($"{siradakiBagaj.BagajTakipNumarasi} güvenlik kontrolünden geçemedi");
                }
            }
            break;
        case "5":
            {
                Console.WriteLine("\n----------Güvenlik Kontrolü----------\n");
                if (guvenlikKuyrugu.Count == 0)
                    Console.WriteLine("Güvenlik kuyruğunda bekleyen bagaj bulunmuyor");
                foreach (var item in guvenlikKuyrugu)
                {
                    item.BagajBilgisiListele();
                }
            }
            break;
        case "6":
            {
                Console.Write("Yüklenecek bagajın takip numarasını giriniz: ");
                string takipNo = Console.ReadLine()?.Trim() ?? "";

                if (bagajBul.TryGetValue(takipNo, out Bagaj? yuklenecekBagaj))
                {
                    if (yuklenecekBagaj.Durum != BagajDurumu.KontroldenGecti)
                    {
                        Console.WriteLine("Yalnızca güvenlik kontrolünden geçmiş bagajlar uçağa yüklenebilir!");
                        break;
                    }

                    yuklenecekBagaj.DurumGuncelle(BagajDurumu.UcagaYuklendi);
                    yuklenenBagajlar.Push(yuklenecekBagaj);
                    if (ucusBul.TryGetValue(yuklenecekBagaj.UcusNumarasi!, out Ucus? ucus))
                    {
                        ucus.YuklenenBagajlar?.Add(yuklenecekBagaj);
                    }
                    Console.WriteLine("Bagaj uçağa başarıyla yüklendi.");
                }
            }
            break;
        case "7":
            {
                if (yuklenenBagajlar.Count == 0)
                {
                    Console.WriteLine("Yüklenen bagaj bulunmuyor");
                    break;
                }
                Bagaj sonBagaj = yuklenenBagajlar.Pop();
                if (string.IsNullOrWhiteSpace(sonBagaj.UcusNumarasi))
                {
                    Console.WriteLine("Ucuş numarası bulunamadı");
                    break;
                }
                if (ucusBul.TryGetValue(sonBagaj.UcusNumarasi, out Ucus? ucus))
                {
                    ucus.YuklenenBagajlar?.Remove(sonBagaj);
                    sonBagaj.DurumGuncelle(BagajDurumu.KontroldenGecti);
                    sonBagaj.KonumGuncelle("Kontrol alanında"); 
                    ucus.MevcutBagajAgirligi = Math.Max(0m, ucus.MevcutBagajAgirligi - sonBagaj.BagajAgirligi);
                }

                Console.WriteLine("Son bagaj yüklemesi geri alındı");
            }
            break;
        case "8":
            {
                Console.Write("Bagaj takip numarasını giriniz: ");
                string bagajTakipNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(bagajTakipNo))
                {
                    Console.WriteLine("Bagaj takip numarası boş olamaz");
                    break;
                }
                if (!bagajBul.TryGetValue(bagajTakipNo, out Bagaj? bagaj))
                {
                    Console.WriteLine("Bagaj bulunamadı");
                    break;
                }
                if (bagaj.Durum != BagajDurumu.KontroldenGecti)
                {
                    Console.WriteLine("Kontrolden geçmiş bagajlar transfer edilebilir");
                    break;
                }
                Console.Write("Yeni uçuş numarasını giriniz: ");
                string yeniUcusNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(yeniUcusNo))
                {
                    Console.WriteLine("Uçuş numarası boş olamaz");
                    break;
                }
                if (!ucusBul.TryGetValue(yeniUcusNo, out Ucus? yeniUcus))
                {
                    Console.WriteLine("Transfer edilecek ucuş bulunamadı");
                    break;
                }
                if (bagaj.UcusNumarasi == yeniUcus.UcusNumarasi)
                {
                    Console.WriteLine("Bagaj zaten bu uçuşta kayıtlı");
                    break;
                }
                if (yeniUcus.MaxBagajKapasitesi < yeniUcus.MevcutBagajAgirligi + bagaj.BagajAgirligi)
                {
                    Console.WriteLine("Yeni uçuşun bagaj kapasitesi aşıldı");
                    break;
                }
                if (string.IsNullOrWhiteSpace(bagaj.UcusNumarasi))
                {
                    Console.WriteLine("Bagaj numarası boş olamaz");
                    break;
                }
                if (ucusBul.TryGetValue(bagaj.UcusNumarasi, out Ucus? eskiUcus))
                {
                    eskiUcus.YuklenenBagajlar?.Remove(bagaj);
                    eskiUcus.MevcutBagajAgirligi = Math.Max(0m, eskiUcus.MevcutBagajAgirligi - bagaj.BagajAgirligi);

                }
                bagaj.UcusNumarasi = yeniUcus.UcusNumarasi;
                yeniUcus.MevcutBagajAgirligi = Math.Max(0m, yeniUcus.MevcutBagajAgirligi + bagaj.BagajAgirligi);
                yeniUcus.YuklenenBagajlar?.Add(bagaj);
                bagaj.KonumGuncelle("Transfer alanında");
                bagaj.DurumGuncelle(BagajDurumu.Transferde);
                Console.WriteLine("Bagaj transferi tamamlandı");
            }
            break;
        case "9":
            {
                Console.Write("Bagaj takip numarasını giriniz: ");
                string bagajNo = Console.ReadLine()?.Trim() ?? "";
                BagajTeslimEt(bagajNo);
            }
            break;
        case "10":
            {
                Console.Write("Bagaj takip numarasını giriniz: ");
                string bagajNo = Console.ReadLine()?.Trim() ?? "";
                BagajKayipMi(bagajNo);
            }
            break;
        case "11":
            KayipBagajListele();
            break;
        case "12":
            {
                Console.Write("Bagaj takip numarasını giriniz: ");
                string bagajTakipNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(bagajTakipNo))
                {
                    Console.WriteLine("Bagaj takip numarası boş olamaz");
                    break;
                }
                if (bagajBul.TryGetValue(bagajTakipNo, out Bagaj? bagaj))
                {
                    bagaj.BagajBilgisiListele();
                }
                else { Console.WriteLine("Bagaj bulunamadı"); }
            }
            break;
        case "13":
            {
                Console.Write("Yolcu numarasını giriniz: ");
                string yolcuNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(yolcuNo))
                {
                    Console.WriteLine("Geçersiz yolcu numarası");
                    break;
                }
                foreach (var item in yolcular)
                {
                    if (item.YolcuNumarasi == yolcuNo)
                    {
                        item.YolcuBilgisiGoster();
                        break;
                    }
                    else { Console.WriteLine("Yolcu bulunamadı"); }
                }
            }
            break;
        case "14":
            {
                Console.Write("Uçuş numarasını giriniz: ");
                string ucusNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(ucusNo))
                {
                    Console.WriteLine("Geçersiz uçuş numarası");
                    break;
                }
                if (ucusBul.TryGetValue(ucusNo, out Ucus? ucus))
                    ucus.UcusBilgisiGoster();
                else
                    Console.WriteLine("Uçuş bulunamadı");

            }
            break;
        case "15":
            {
                if (bagajlar.Count == 0)
                    Console.WriteLine("Kayıtlı bagaj yok");
                else
                {
                    foreach (var item in bagajlar)
                    {
                        item.BagajBilgisiListele();
                    }
                }
            }
            break;
        case "16":
            Console.WriteLine(Rapor());
            break;
        default:
            Console.WriteLine("Geçersiz seçim!");
            break;
    }
}
while (secim != "0");


bool YolcuEkle(Yolcu yolcu)
{
    if (yolcu == null || string.IsNullOrWhiteSpace(yolcu.YolcuNumarasi))
    {
        Console.WriteLine("Yolcu numarası boş olamaz");
        return false;
    }
    if (YolcuKontrol(yolcu.YolcuNumarasi))
    {
        Console.WriteLine("Bu yolcu numarası sistemde kayıtlı");
        return false;
    }
    //uçuş numarasını kontrol et, uçuş yoksa sonlandır
    if (string.IsNullOrEmpty(yolcu.UcusNumarasi) || !ucusBul.ContainsKey(yolcu.UcusNumarasi))
    {
        Console.WriteLine("Uçuş numarası geçersiz veya uçuş bulunamadı");
        return false;
    }
    yolcular.Add(yolcu);
    //Console.WriteLine("Yolcu başarıyla eklendi");
    return true;
}
bool YolcuKontrol(string yolcuNo)
{
    if (string.IsNullOrWhiteSpace(yolcuNo))
        return false;

    foreach (var y in yolcular)
    {
        if (y.YolcuNumarasi == yolcuNo)
            return true;
    }
    return false;
}
bool BagajEkle(Bagaj bagaj)
{
    if (bagaj == null || string.IsNullOrWhiteSpace(bagaj.YolcuNumarasi))
    {
        Console.WriteLine("Bagaj bilgileri ya da yolcu numarası tam girilmelidir!");
        return false;
    }
    if (string.IsNullOrWhiteSpace(bagaj.UcusNumarasi) || !ucusBul.TryGetValue(bagaj.UcusNumarasi, out Ucus? ucus))
    {
        Console.WriteLine("Uçuş numarası geçersiz veya uçuş bulunamadı.");
        return false;
    }
    if (!YolcuKontrol(bagaj.YolcuNumarasi))
    {
        Console.WriteLine("Yolcu uçuş için kayıt  yaptırmalı.");
        return false;
    }
    if (bagaj.BagajAgirligi <= 0)
    {
        Console.WriteLine("Geçerli bir bagaj ağırlığı giriniz!");
        return false;
    }
    if (ucus.MaxBagajKapasitesi <= ucus.MevcutBagajAgirligi + bagaj.BagajAgirligi)
    {
        Console.WriteLine("Uçağın bagaj kapasitesi doldu");
        return false;
    }
    bagajBul.TryAdd(bagaj.BagajTakipNumarasi, bagaj);
    bagajlar.Add(bagaj);
    guvenlikKuyrugu.Enqueue(bagaj);
    yuklenenBagajlar.Push(bagaj);

    foreach (var item in yolcular)
    {
        if (bagaj.YolcuNumarasi == item.YolcuNumarasi && bagaj.UcusNumarasi == item.UcusNumarasi)
        {
            item.Bagajlar.Add(bagaj);
            break;
        }
    }
    ucus.MevcutBagajAgirligi += bagaj.BagajAgirligi;
    return true;
}
bool UcusEkle(Ucus ucus)
{
    if (ucus == null || string.IsNullOrWhiteSpace(ucus.UcusNumarasi))
    {
        Console.WriteLine("Uçuş numarası boş olamaz!");
        return false;
    }
    if (ucusBul.ContainsKey(ucus.UcusNumarasi))
    {
        Console.WriteLine("Bu ucuş numarası sistemde kayıtlı");
        return false;
    }
    if (ucus.MaxBagajKapasitesi <= 0)
    {
        Console.WriteLine("Uçak bagaj kapasitesi negatif ya da sıfır olamaz!");
        return false;
    }
    //ucus.MevcutBagajAgirligi = 0;
    ucusBul.TryAdd(ucus.UcusNumarasi, ucus);
    ucuslar.Add(ucus);
    return true;
}
void BagajTeslimEt(string bagajNo)
{
    if (string.IsNullOrWhiteSpace(bagajNo))
    {
        Console.WriteLine("Bagaj numarası boş olamaz");
        return;
    }
    if (!bagajBul.TryGetValue(bagajNo, out Bagaj? bagaj))
    {
        Console.WriteLine("Bagaj bulunamadı");
        return;
    }
    if (bagaj?.Durum == BagajDurumu.TeslimEdildi)
    {
        Console.WriteLine("Bagaj zaten teslim edilmiş");
        return;
    }
    if (bagaj?.Durum != BagajDurumu.KontroldenGecti && bagaj?.Durum != BagajDurumu.UcagaYuklendi)
    {
        Console.WriteLine("Bagajın kontrolden geçtiğinden ya da uçağa yüklendiğinden emin olunuz");
        return;
    }
    if (string.IsNullOrWhiteSpace(bagaj.UcusNumarasi))
    {
        Console.WriteLine("Bagaj uçuş numarası boş olamaz");
        return;
    }
    if (!ucusBul.TryGetValue(bagaj.UcusNumarasi, out Ucus? ucus))
    {
        Console.WriteLine("Uçuş bulunamadı");
        return;
    }
    ucus.YuklenenBagajlar?.Remove(bagaj);
    ucus.MevcutBagajAgirligi = Math.Max(0m, ucus.MevcutBagajAgirligi - bagaj.BagajAgirligi);
    bagaj.KonumGuncelle("Teslim alanında");
    bagaj.DurumGuncelle(BagajDurumu.TeslimEdildi);
    Console.WriteLine($"{bagaj.BagajTakipNumarasi} numaralı bagaj başarıyla teslim edildi.");
}
void BagajKayipMi(string bagajNo)
{
    if (string.IsNullOrWhiteSpace(bagajNo))
    {
        Console.WriteLine("Bagaj numarası boş olamaz");
        return;
    }
    if (!bagajBul.TryGetValue(bagajNo, out Bagaj? bagaj))
    {
        Console.WriteLine("Bagaj bulunamadı");
        return;
    }
    if (bagaj.Durum == BagajDurumu.Kayip)
    {
        Console.WriteLine("Bagaj kayıp olarak bildirilmiş");
        return;
    }
    if (bagaj.Durum == BagajDurumu.TeslimEdildi)
    {
        Console.WriteLine("Bagaj telim edilmiş");
        return;
    }
    if (string.IsNullOrWhiteSpace(bagaj.UcusNumarasi))
    {
        Console.WriteLine("Uçuş numarası boş olamaz");
        return;
    }
    if (ucusBul.TryGetValue(bagaj.UcusNumarasi, out Ucus? ucus))
    {
        ucus.YuklenenBagajlar?.Remove(bagaj);
        ucus.MevcutBagajAgirligi = Math.Max(0m, ucus.MevcutBagajAgirligi - bagaj.BagajAgirligi);
    }
    bagaj.KonumGuncelle("Kayıp bürosunda");
    bagaj.DurumGuncelle(BagajDurumu.Kayip);
    Console.WriteLine($"{bagajNo} numaralı bagaj kayıp");
}
void KayipBagajListele()
{
    foreach (var item in bagajBul.Values)
    {
        if (item.Durum == BagajDurumu.Kayip)
        {
            item.BagajBilgisiListele();
        }
    }
}
decimal ToplamBagajAgirligi()
{
    decimal sonuc = 0m;
    foreach (var item in bagajlar)
    {
        sonuc += item.BagajAgirligi;
    }
    return sonuc;
}
decimal ToplamUcret()
{
    decimal sonuc = 0;
    foreach (var item in bagajlar)
    {
        sonuc += item.UcretHesapla();
    }
    return sonuc;
}
Bagaj? EnAgirBagaj()
{
    if (bagajlar.Count == 0) return null;
    Bagaj enAgirBagaj = bagajlar[0];
    for (int i = 1; i < bagajlar.Count; i++)
    {
        if (enAgirBagaj.BagajAgirligi < bagajlar[i].BagajAgirligi)
            enAgirBagaj = bagajlar[i];
    }
    return enAgirBagaj;
}
decimal OrtalamaBagajAgirligi()
{
    if (bagajlar.Count == 0) return 0m;
    decimal sonuc = 0;
    sonuc = ToplamBagajAgirligi() / (decimal)bagajlar.Count;
    return sonuc;
}
int KayipBagajSayisi()
{
    int kayip = 0;
    if (bagajlar.Count == 0) return 0;
    foreach (var item in bagajlar)
    {
        if (item.Durum == BagajDurumu.Kayip)
            kayip++;
    }
    return kayip;
}
int TeslimEdilenBagajSayisi()
{
    int teslimEdildi = 0;
    if (bagajlar.Count == 0) return 0;
    foreach (var item in bagajlar)
    {
        if (item.Durum == BagajDurumu.TeslimEdildi)
            teslimEdildi++;
    }
    return teslimEdildi;
}
int KontrolBekleyenBagajSayisi()
{
    int kontrolBekleyen = 0;
    if (bagajlar.Count == 0) return 0;
    foreach (var item in bagajlar)
    {
        if (item.Durum == BagajDurumu.KontrolBekliyor)
            kontrolBekleyen++;
    }
    return kontrolBekleyen;
}
Yolcu EnFazlaBagajiOlanYolcu()
{
    if (yolcular.Count == 0) Console.WriteLine("Henüz yolcu eklenmemiş"); ;
    Yolcu yolcu = yolcular[0];
    for (int i = 1; i < yolcular.Count; i++)
    {
        if (yolcu.Bagajlar.Count < yolcular[i].Bagajlar.Count)
            yolcu = yolcular[i];
    }
    return yolcu;
}
string Rapor()
{
    StringBuilder sb = new StringBuilder();
    sb.AppendLine("\n=====Havalimanı Raporu=====\n");
    sb.AppendLine($"Toplam kayıtlı yolcu sayısı: {yolcular.Count}");
    sb.AppendLine($"Toplam kayıtlı bagaj sayısı: {bagajlar.Count}");
    sb.AppendLine($"Toplam bagaj ağırlığı: {ToplamBagajAgirligi():F2}");
    sb.AppendLine($"Toplam ücret: {ToplamUcret():N2}");
    sb.AppendLine($"En ağır bagaj: {(EnAgirBagaj() != null ? $"{EnAgirBagaj()?.BagajTakipNumarasi} {EnAgirBagaj()?.BagajAgirligi} kg" : "Kayıtlı bagaj yok")} ");
    sb.AppendLine($"Ortalama bagaj ağırlığı: {OrtalamaBagajAgirligi():F2}");
    foreach (var ucus in ucuslar)
    {
        decimal kapasite = ucus.MaxBagajKapasitesi > 0 ? (ucus.MevcutBagajAgirligi/ucus.MaxBagajKapasitesi) * 100 : 0m;
        sb.AppendLine($"{ucus.UcusNumarasi} numaralı uçak kapasite kullanım oranı: {kapasite:F2}");
    }
    sb.AppendLine($"Kayıp bagaj sayısı: {KayipBagajSayisi()}");
    sb.AppendLine($"Teslim edilen bagaj sayısı: {TeslimEdilenBagajSayisi()}");
    sb.AppendLine($"Kontrol bekleyen bagaj sayısı: {KontrolBekleyenBagajSayisi()}");
    sb.AppendLine($"Bagaj türlerine göre dağılım\n\tStandart bagaj sayısı: {StandartBagaj.standartBagajSayac}\n\tKabin bagaj sayısı: {KabinBagaj.kabinBagajSayac}\n\tÖzel bagaj sayısı: {OzelBagaj.ozelBagajSayac}");
    sb.AppendLine($"En fazla bagaja sahip yolcunun bagaj numarası: {EnFazlaBagajiOlanYolcu().YolcuNumarasi} Adı: {EnFazlaBagajiOlanYolcu().YolcuAdSoyad} Bagaj Adedi: {EnFazlaBagajiOlanYolcu().Bagajlar.Count}");

    return sb.ToString();
}
