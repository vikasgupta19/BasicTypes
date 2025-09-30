// See https://aka.ms/new-console-template for more information
using BasicTypes;

Console.WriteLine("Hello, World!");

Referencetypes r = new Referencetypes();
Grade b = new Grade();
b.Name = "Name";
b.Price = 0;
Console.WriteLine("Default");
Console.WriteLine(b.Name);
Console.WriteLine(b.Price);

Grade b1 = new Grade();
b1.Name = "Name";
b1.Price = 0;
Console.WriteLine("Method1");
r.Method1(b1);
Console.WriteLine(b1.Name);
Console.WriteLine(b1.Price);

Grade b2 = new Grade();
b2.Name = "Name";
b2.Price = 0;
Console.WriteLine("Method2");
r.Method2(ref b2);
Console.WriteLine(b2.Name);
Console.WriteLine(b2.Price);

Grade b3 = new Grade();
b3.Name = "Name";
b3.Price = 0;
Console.WriteLine("Method3");
r.Method3(out b3);
Console.WriteLine(b3.Name);
Console.WriteLine(b3.Price);

Grade b4 = new Grade();
b4.Name = "Name";
b4.Price = 0;
Console.WriteLine("Method4");
r.Method4(b4);
Console.WriteLine(b4.Name);
Console.WriteLine(b4.Price);
