//using System.Text.RegularExpressions;

//string s = "456-435-2318";
//string pattern = "[0-9]{3}-[0-9]{3}-[0-9]{4}$";

//if (Regex.IsMatch(s, pattern, RegexOptions.IgnoreCase))
//    Console.WriteLine("ОК");
//else Console.WriteLine("No");


//30 базовый уровень
//using System.Text.RegularExpressions;

//string pattern = "^[A-Za-z]$";
//Console.WriteLine("Введите строку:");
//string text=Console.ReadLine()!;
//for (int i = 0; i < text.Length; i++)
//{
//    if (Regex.IsMatch(text[i],ToString(),pattern))
//    {
//        text = text.Remove(i, 1);
//        i--;
//    }
//}
//Console.WriteLine(text);

//30 средний уровень
using System.Text.RegularExpressions;
string pattern = @"\b(sin|cos|log)/b";
Console.WriteLine("Введите строки:");
string text=Console.ReadLine()!;
string result = Regex.Replace(text, pattern, "$1(",RegexOptions.IgnoreCase);
Console.WriteLine();
