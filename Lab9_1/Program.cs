//20 уровень базовый вариант
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.Write("Введите а:");
double a = double.Parse(Console.ReadLine()!);
Console.Write("Введите b:");
double b = double.Parse(Console.ReadLine()!);
Numbers numbers = new Numbers(a, b);
numbers.Print();  

Console.Write("Введите x:");
double x = double.Parse(Console.ReadLine()!);
SumNumbers sumnumbers = new SumNumbers(a, b, x);
sumnumbers.Print();

public class Numbers
{
    private double a;
    public double A
    {
        get { return a; }
        set { a = value; }
    }
    private double b;
    public double B
    {
        get { return b; }
        set { b = value; }
    }
    public Numbers(double _a, double _b)
    {
        A = _a;
        B = _b;
    }
    private double R()
    {
        return (A * A) - (B * B);
    }
    public void Print()
    {
        Console.WriteLine(R());
    }
}
class SumNumbers : Numbers
{
    private double x;
    public double X
    {
        get { return x; }
        set { x = value; }
    }
    public SumNumbers(double _a, double _b, double _x):base (_a, _b)
    {
        X = _x;
    }
    private double Res()
    {
        return A * (X * X) + B;
    }
    public new void Print()
    {
        base.Print();
        Console.WriteLine(Res());
    }
}



