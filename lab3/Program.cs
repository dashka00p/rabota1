//Console.WriteLine("Hello, World!");
//int s = 0;
//int k = 0;
//int n;
//Console.WriteLine("Введите числа:");
//do
//{
//    try
//    {
//        n = int.Parse(Console.ReadLine());
//        s = s + n;
//        k = k + 1;
//    }
//    catch (Exception e)
//    {
//        Console.WriteLine(e.Message);
//    }
//}
//while (n != 0);
//k = k - 1;
//Console.WriteLine($"Сумма чисел:{s},количество{k}");


//int k = 6;
//Console.WriteLine(++k);
//Console.WriteLine(k);
//Console.WriteLine(++k*k--);
//Console.WriteLine(k);


//double s = 0;
//int k = 0;
//Console.WriteLine("Введите числа:");
//do
//{
//    try
//    {
//        int n = int.Parse(Console.ReadLine());
//        if (n < 0) break;
//        s += n;
//        k++;
//    }
//    catch (Exception e)
//    {
//        Console.WriteLine(e.Message);
//    }
//}
//while (true);
//Console.WriteLine($"Среднее арифметическое:{s / k:F2}");

//Console.Write("Введите число");
//int n = int.Parse(Console.ReadLine());
//int k3 = 0;
//int kLast = 0;
//int Kodd = 0;
//int sumGreater5 = 0;
//long multGreater= 0;
//int K05= 0;
//int last = n % 10;
//while (n != 0)
//{
//    int temp = n % 10;
//    if (temp == 3) k3++;
//    if (temp == last) kLast++;
//    if (temp%2 ==0) Kodd++;
//    if (temp>5)sumGreater5+=temp;
//    if (temp>7) multGreater+=temp;
//    if (temp == 0 || temp == 5) K05++;
//    n /= 10;
//}
//Console.WriteLine($"Количество 3: {k3}");
//Console.WriteLine($"Последняя цифра встречается: {kLast}");
//Console.WriteLine($"Количсевто четных: {Kodd}");
//Console.WriteLine($"Сумма больше 5:{sumGreater5}");
//Console.WriteLine($"Произведение его цифр больше 7:{multGreater}");
//Console.WriteLine($"Встречаются цифры 0 и 5:{K05} раз");

//for (int i = 1; i <= 9; i++);
//{ 
//    for (int j = 1; j <= 9; j++);
//    {
//        Console.Write($"{i}*{j}={i*j}");
//    }
//    Console.WriteLine();
//}

//Console.WriteLine("Введите количество учащихся в классе (N):");
//int n =int.Parse(Console.ReadLine());
//double s = 0;
//do
//{
//    try
//    {
//        double m = double.Parse(Console.ReadLine());
//        int i = 0;
//        if (i == n) break;
//        else
//        {
//            s += m;
//            i++;
//        }
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine(ex.Message);
//    }
//}
//while (true);
//Console.WriteLine($"Среднее арифметическое: {s / n:f2}");

