using System;
using System.Collections.Generic;
using System.Text;

namespace _20_WinForm_2
{
    internal class Ogrenci
    {
        public string AdSoyad { get; set; }
        public string Universite { get; set; }
        public string Cinsiyet { get; set; }
        public int Yas { get; set; }
        public string Adres { get; set; }
        public List<string> Dersler { get; set; } = new List<string>();
        public string Telefon { get; set; }
        public DateTime DogumTarihi { get; set; }
    }
}
