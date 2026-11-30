using System;
using System.Collections.Generic;
using System.Text;

namespace _18_Proje
{
    internal interface IElektrikliArac
    {
        double BataryaKapasitesi { get; set; }
        double MaksimumMenzil { get; set; }

        void BataryaDurumuGoster();
        double SarjSuresiHesapla();
    }
}
