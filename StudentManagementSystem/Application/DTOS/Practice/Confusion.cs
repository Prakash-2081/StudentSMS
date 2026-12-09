namespace Application.DTOS.Practice
{
    public static class Confusion
    {
        public static void abc()
        {

            //string[] fruits = ["Apple", "Banana", "Mango", "PineApple", "Apple"];
            //string[] newf = fruits.Distinct().ToArray();
            int x = 5;
            int y = x++;  //this is an example of value type int,float,decimal,double,struct,char,enum
            y = 8; // changing value doesnot affect to x.

            string fruit1 = "Apple";
            string fruit2 = fruit1;
            fruit1 = "hh";
            Console.WriteLine($"{fruit1}");
            Console.WriteLine($"{fruit2}");

            int a = 5;
            int b = a;
            b = 555;
            Console.WriteLine(a);
            //Station s1=new Station();
            //Station s2 = s1;

            //s1.Name = "Kathmandu";
            ////s2.Name = "Lalitpur";
            //Console.WriteLine(s1.Name);
            //Console.WriteLine(s2.Name);

            Station s1 = new Station();
            Station s2 = new Station();

            s1.Name = "Kathmandu";
            s2.Name = "Lalitpur";
            Console.WriteLine(s1.Name);
            Console.WriteLine(s2.Name);
            Console.WriteLine(b);

        var list = new List<Counter> { new Counter() };
        var c = list[0];
        c.Increment();  
        Console.WriteLine($"value: {list[0].Value}");

            //var ac =  Point(1, 2);
            //var bc = Point(1, 2);

            //Console.WriteLine($"{ac == bc}, {ReferenceEquals(ac, bc)}"); 

      

            var actions = new List<Action>();
            for (int i = 0; i < 3; i++)
            {
                actions.Add(() => Console.Write(i));
            }

            foreach (var action in actions)
            {
                action();
            }
        }
    }
    
       public struct Counter
        {
            public int Value;
            public void Increment() => Value++;
        }
}
