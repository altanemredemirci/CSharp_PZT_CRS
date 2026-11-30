namespace _19_OOP_Generic_4_Kisitlamalar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Metotlar<Personel> metotlar = new Metotlar<Personel>();

            Metotlar<Mudur> metotlar2 = new Metotlar<Mudur>();

            //Personel personel1 = new Personel();

            SadecePersonel<Personel> sadecePersonel = new SadecePersonel<Personel>();

            Test<int, Mudur, Personel> test = new Test<int, Mudur, Personel>();
        }
    }


}
