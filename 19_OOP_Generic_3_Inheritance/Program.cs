namespace _19_OOP_Generic_3_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BaseClass<string> baseClass = new BaseClass<string>();


            ChildClass childClass = new ChildClass();

            childClass.GenericProperty = 10;

            ChildClass2<string> childClass2 = new ChildClass2<string>();

            childClass2.GenericProperty = "Altan Emre";

            ChildClass3<string> childClass3 = new ChildClass3<string>();

            childClass3.GenericProperty = 10.5;
            childClass3.MyProperty = "C# ve .Net Dersi";


        }
    }

    class BaseClass<T>
    {
        public T GenericProperty { get; set; }
    }

    class ChildClass : BaseClass<int>
    {
        //BaseClass'taki GenericProperty int veri tipinde oldu.
    }

    class ChildClass2<T> : BaseClass<T>
    {
        //Nesne türetirken T yerine hangi tip gönderilirse BaseClass içindeki GenericProperty o veri tipinde olacak.
    }

    class ChildClass3<T> : BaseClass<double>
    {
        public T MyProperty { get; set; }
    }
}
