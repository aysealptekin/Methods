using Methods;
using System;

class Program
{
    static void Main(string[] args)
    {

        Product tisort1 = new Product();
        tisort1.UrunAdi = "oslo tisort";
        tisort1.Fiyati = 89;
        tisort1.Aciklama = "oversize";

        Product tisort2 = new Product();
        tisort2.UrunAdi = "crop";
        tisort2.Fiyati = 98;
        tisort2.Aciklama = "gzltst";

        Product[] tisortler = new Product[] { tisort1, tisort2 };

        foreach (var t in tisortler)
        {
            Console.WriteLine(t.UrunAdi);
            Console.WriteLine(t.Fiyati);
            Console.WriteLine(t.Aciklama);
        }

        Console.WriteLine("-----------methodlar-------------"); 

        SepetManager sepetManager = new SepetManager();
        sepetManager.Ekle(tisort1);

        sepetManager.Ekle2("berkl tisort", "oversize", 34);
    }
}
