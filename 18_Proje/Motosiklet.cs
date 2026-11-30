using System;
using System.Collections.Generic;
using System.Text;

namespace _18_Proje
{
    //            Kira ücreti hesaplama: Günük kira x gün sayısı x(yan çanta varsa günlük 50 tl ekstra)
    internal class Motosiklet:Arac
    {
        public int MotorHacmi { get; set; }
        public bool YanCantaVarMi { get; set; }

        public Motosiklet(string marka,string model, int yil, string plaka, double gunlukKiralamaBedeli,int motorHacmi, bool yanCantaVarMi):base(marka,model,yil,plaka,gunlukKiralamaBedeli)
        {
            MotorHacmi = motorHacmi;
            YanCantaVarMi = yanCantaVarMi;
        }

        public override double KiraUcretiHesapla(int gun)
        {
            return GunlukKiralamaBedeli * gun + (YanCantaVarMi ? 50 : 0);
        }

        public override void AracBilgileriniGoster()
        {
            GenelBilgi();
            Console.WriteLine(MotorHacmi);
            Console.WriteLine("Yan Çanta Var Mı:"+YanCantaVarMi);
        }

        public override string AracTipiGoster()
        {
            throw new NotImplementedException();
        }
    }
}
