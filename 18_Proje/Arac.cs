using System;
using System.Collections.Generic;
using System.Text;

namespace _18_Proje
{
    abstract internal class Arac
    {
        //Abstract class: Sadece miras olarak alınabilen üzerinden nesne oluşturulamayan class
        //Abstract method: Gövdesi olmayan sadece tanımı bulunan ve miras olarak aktırıldığı class içerisinde gövdesi yazılan metotlardır.Miras olarak çekilmesi zorunludur.

        public string Marka { get; set; }
        public string Model { get; set; }
        public int Yil { get; set; }
        public string Plaka { get; set; }
        public double GunlukKiralamaBedeli { get; set; }

        public Arac(string marka, string model, int yil, string plaka, double gunlukKiralamaBedeli)
        {
            Marka = marka;
            Model = model;
            Yil = yil;
            Plaka = plaka;
            GunlukKiralamaBedeli = gunlukKiralamaBedeli;
        }

        abstract public double KiraUcretiHesapla(int gun);
        abstract public void AracBilgileriniGoster();
        abstract public string AracTipiGoster();

        public virtual void GenelBilgi()
        {
            Console.WriteLine(Marka);
            Console.WriteLine(Model);
            Console.WriteLine(Yil);
            Console.WriteLine(Plaka);
            Console.WriteLine(GunlukKiralamaBedeli);
        }
    }
}
