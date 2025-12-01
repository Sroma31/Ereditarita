using System;

class Program
{
    static void Main()
    {
        Rettangolo r = new Rettangolo();
        r.assegnaBase(5);
        r.assegnaAltezza(10);
        r.CalcolaArea();
        Console.WriteLine("L'area del rettangolo e': " + r.Area);



        Circle c = new Circle();    
        c.assegnaRaggio(7);
        c.CalculateArea();
        Console.WriteLine("L'area del cerchio e': " + c.Area);
    }
}