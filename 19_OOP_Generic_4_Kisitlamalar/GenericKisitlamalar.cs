using System;
using System.Collections.Generic;
using System.Text;

namespace _19_OOP_Generic_4_Kisitlamalar
{
    internal class GenericKisitlamalar
    {

    }

    class Personel
    {

    }

    class Mudur
    {

    }

    class Memur
    {

    }
    //Gönderilecek T tipinin mutlaka bir class olması kısıtını verdim.
    class Metotlar<T> where T : class
    {
        public void Kaydet(T nesne)
        {

        }

        public void Guncelle(T nesne)
        {

        }

        public void Sil(T nesne)
        {

        }
        public void Listele(T nesne)
        {

        }

    }

    class SadecePersonel<T> where T : Personel
    {

    }

    class Test<T,K,L> where T : struct
                       where K : class
                       where L : Personel
    {

    }
}
