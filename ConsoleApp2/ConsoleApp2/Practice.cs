namespace ConsoleApp2
{
    public static class Practice
    {
        public static void Abc()
        {
            Console.WriteLine("Hello, World!");
            int a = 10;
            Console.WriteLine($"Value of a is: {a}");
            int b = ++a;
            Console.WriteLine($"Value of a is: {a},b={b}");
            //DerivedClass baseClass = new BaseClass();/// this doesnot work bcz all derivedclass doesnot comes in baseclass
            BaseClass baseClass=new DerivedClass();
            Console.WriteLine(baseClass.Name());
            Console.WriteLine(baseClass.Address());
            Console.WriteLine(baseClass.DOB);
        }
    }
        public class BaseClass
        {
            public int Age { get; set; }
            public string Name() => "Prakash";
            public virtual string Address() => "Kathmandu";
            public string DOB = "Fake";
        }
        public class DerivedClass : BaseClass
        {
            public string Name() => "Pragya";
            public override string Address() => "Bhakatapur";
            public string DOB = "Real";
        }
    }
