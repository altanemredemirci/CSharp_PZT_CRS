using System;
using System.Collections.Generic;
using System.Text;

namespace _19_OOP_Generic_6_Ornek
{
    internal class Ogretmen
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public List<string> Egitimler { get; set; } = new List<string>();
    }
}
