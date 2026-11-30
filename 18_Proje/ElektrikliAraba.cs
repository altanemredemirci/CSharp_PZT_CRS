using System;
using System.Collections.Generic;
using System.Text;

namespace _18_Proje
{
    internal class ElektrikliAraba:Araba,IElektrikliArac
    {
        public double BataryaKapasitesi { get; set; }
        public double MaksimumMenzil { get; set; }

        public ElektrikliAraba(string marka, string model, int yil, string plaka,double gunlukKiralamaBedeli,int kapiSayisi, string vitesTipi, double bataryaKapasitesi, double maksimumMenzil):base(marka,model,yil,plaka,gunlukKiralamaBedeli,kapiSayisi,vitesTipi)
        {
            BataryaKapasitesi = bataryaKapasitesi;
            MaksimumMenzil = maksimumMenzil;
        }


        public void BataryaDurumuGoster()
        {
            throw new NotImplementedException();
        }

        public double SarjSuresiHesapla()
        {
            return BataryaKapasitesi / 10;
        }

        public override void AracBilgileriniGoster()
        {
            base.AracBilgileriniGoster();
            Console.WriteLine(BataryaKapasitesi);
            Console.WriteLine(MaksimumMenzil);
        }

        public override double KiraUcretiHesapla(int gun)
        {
            return GunlukKiralamaBedeli * gun * 0.95;
        }
    }
}
