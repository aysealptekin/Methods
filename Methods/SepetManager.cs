using System;
using System.Collections.Generic; //veri setleri olusturmada etkili
using System.Linq; //diziler ve listelerde gruplama filtreleme yapar
using System.Text; //
using System.Threading.Tasks; //hiz icin ayni anda is yapar

namespace Methods
{
    internal class SepetManager
    {
        public void Ekle(Product product1)
        {
            Console.WriteLine("sepete eklendi. " + product1.UrunAdi);
        }
        public void Ekle2(string UrunAdi, string aciklama, int fiyat)
        {
            Console.WriteLine("sepete eklendi. " + UrunAdi);
        }
    }
}
