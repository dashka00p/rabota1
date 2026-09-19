//Console.WriteLine("Введите ваше имя:");
//string name = Console.ReadLine();
//Console.WriteLine("Меня зовут " + name);
//Console.WriteLine("Меня зовут {0}", name);
//Console.WriteLine($"Меня зовут {name}");

//Console.Write("Введите x:");
//int x= int.Parse(Console.ReadLine());
//Console.Write("Введите y:");
//int y= Convert.ToInt32(Console.ReadLine());
//int s = x + y;
//Console.WriteLine($"{x}+{y}={s}");

//float x = 3.7F;
//double y = Math.Pow(x, 7);
//Console.Write("Введите угол в градусах:");
//double angle = double.Parse(Console.ReadLine());
//double y=Math.Sin(angle*Math.PI/180);
//Console.WriteLine($"y={y:f2}");

//Console.Write("Введите степень числа:");
//double number = double.Parse(Console.ReadLine());
//double y = Math.Exp(7 * number);
//Console.Write("Введите y:");
//double y = int.Parse(Console.ReadLine());
//double Z = 3*y+Math.Sqrt(y*y*y+1);
//Console.WriteLine($"Z={Z:f2}");

//Console.WriteLine($"{Math".PI:f2}");

//Console.WriteLine($"{Math.E:f1}");

//Console.Write("Введите число а:");
//int a = int.Parse(Console.ReadLine);
//Console.WriteLine("Вы ввели число {a}");

//Console.WriteLine("1 13 49");
//Console.WriteLine("7 15 100");
//try
//{
//    Console.Write("Введите а:");
//    double a = double.Parse(Console.ReadLine());
//    Console.Write("Введите b:");
//    double b = double.Parse(Console.ReadLine());
//    Console.Write("Введите c:");
//    double c = double.Parse(Console.ReadLine());
//    double d = (-b + Math.Sqrt(b * b - 4 * a * c)) / (2 * a);
//    Console.WriteLine($"{d:F2}");
//}
//catch (Exception ex)
//{
////    Console.WriteLine(ex.Message);
//}
//try
//{
//    Console.Write("Введите радиус:");
//    double R = double.Parse(Console.ReadLine());
//    double D = 2 * R;
//    Console.WriteLine($"Диаметр окружности:{D:F2}");
//}
//catch(Exception ex);
//{
//    Console.WriteLine(ex.Message);
//}

//try
//{
//    Console.Write("Введите количество сантиметров:");
//    int sm = int.Parse(Console.ReadLine());
//    int m = sm / 100;
//    Console.WriteLine($"Полных метров {m}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//try
//{
//    Console.Write("Введите массу в кг:");
//    int kg = int.Parse(Console.ReadLine());
//    int ct = kg / 100;
//    Console.WriteLine($"Полных центнеров {ct}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//try
//{
//    Console.Write("Введите массу в кг:");
//    int kg = int.Parse(Console.ReadLine());
//    int t = kg / 1000;
//    Console.WriteLine($"Полных тонн {t}:");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//try
//{
//    Console.Write("Ведите расстояние в метрах:");
//    int m = int.Parse(Console.ReadLine());
//    int km = m / 1000;
//    Console.WriteLine($"Полных километров {km}:");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//Console.Write("Введите четырехзначное число:");
//int n=int.Parse(Console.ReadLine());
//int a = n % 10;
//int b = n % 100 / 10;
//int c = n % 1000 / 100;
//int d = n / 1000;
//int s = a + b + c + d;
//Console.WriteLine(s);

try
{
    Console.Write("число 564:");
    int x = (564 % 10) * 100 + (564 / 10);
    Console.WriteLine($"Начальное число х: {x}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}




