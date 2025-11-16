
Console.Write("Введите число a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число b: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число c: ");
double c = Convert.ToDouble(Console.ReadLine());

//double i;
//i = a % 5;

if (a < b & b < c)
{
    Console.WriteLine($"a < b < c.");
}
else if (b > a & a > c)
{
    Console.WriteLine($"b > a > c.");
}