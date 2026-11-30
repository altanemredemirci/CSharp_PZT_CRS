namespace _19_OOP_Generic_5_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] metinler = { "Kaan", "Efe", "Ege", "Buse" };
            bool[] durumlar = { true, false, false, true, true };
            int[] sayilar = { 1, 2, 3, 4 };
            char[] karakterler = { 'a', 'b', '?', '1' };

            GenericDiziYazdir(metinler);
            GenericDiziYazdir(durumlar);
            GenericDiziYazdir(sayilar);
            GenericDiziYazdir(karakterler);

        }

        static void GenericDiziYazdir<T>(T[] dizi)
        {
            foreach (var item in dizi)
            {
                Console.WriteLine(item);
            }
        }
    }
}
