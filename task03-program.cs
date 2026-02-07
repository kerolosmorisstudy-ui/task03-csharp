//class Task1_Parse_Convert
//{
//    static void Main()
//    {
//        Console.Write("Enter a number: ");
//        string input = Console.ReadLine();

//        try
//        {
//            int num1 = int.Parse(input);
//            Console.WriteLine("Using int.Parse: " + num1);

//            int num2 = Convert.ToInt32(input);
//            Console.WriteLine("Using Convert.ToInt32: " + num2);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("Error: " + ex.Message);
//        }
//    }
//}

//using System;

//class Task2_TryParse
//{
//    static void Main()
//    {
//        Console.Write("Enter number: ");
//        string input = Console.ReadLine();

//        if (int.TryParse(input, out int number))
//        {
//            Console.WriteLine("Valid number: " + number);
//        }
//        else
//        {
//            Console.WriteLine("Invalid input!");
//        }
//    }
//}

//using System;

//class Task3_GetHashCode
//{
//    static void Main()
//    {
//        object obj;

//        obj = 10;
//        Console.WriteLine("HashCode (int): " + obj.GetHashCode());

//        obj = "Hello";
//        Console.WriteLine("HashCode (string): " + obj.GetHashCode());

//        obj = 3.14;
//        Console.WriteLine("HashCode (double): " + obj.GetHashCode());
//    }
//}

//using System;

//class Person
//{
//    public string Name;
//}

//class Task4_ReferenceEquality
//{
//    static void Main()
//    {
//        Person p1 = new Person();
//        p1.Name = "kerolos";

//        Person p2 = p1;

//        p1.Name = "moris";

//        Console.WriteLine("p2 Name: " + p2.Name);
//    }
//}



//using System;

//class Task5_StringImmutable
//{
//    static void Main()
//    {
//        string s = "Hello";
//        Console.WriteLine("Before: " + s.GetHashCode());

//        s += " Hi Willy";

//        Console.WriteLine("After: " + s.GetHashCode());
//    }
//}

//using System;
//using System.Text;

//class Task6_StringBuilder
//{
//    static void Main()
//    {
//        StringBuilder sb = new StringBuilder("Hello");
//        Console.WriteLine("Before: " + sb.GetHashCode());

//        sb.Append(" Hi Willy");

//        Console.WriteLine("After: " + sb.GetHashCode());
//    }
//}


//using System;

//class Task7_StringFormatting
//{
//    static void Main()
//    {
//        Console.Write("Enter first number: ");
//        int a = int.Parse(Console.ReadLine());

//        Console.Write("Enter second number: ");
//        int b = int.Parse(Console.ReadLine());

//        Console.WriteLine("Sum is " + (a + b));
//        Console.WriteLine(string.Format("Sum is {0}", a + b));
//        Console.WriteLine($"Sum is {a + b}");
//    }
//}

//using System;
//using System.Text;

//class Task8_StringBuilderOperations
//{
//    static void Main()
//    {
//        StringBuilder sb = new StringBuilder("Hello World");

//        sb.Append("!!!");
//        sb.Replace("World", "C#");
//        sb.Insert(5, " Amazing");
//        sb.Remove(0, 6);

//        Console.WriteLine(sb.ToString());
//    }
//}
