double number1, number2;

Console.Write("Digite um número: ");
number1 = double.Parse(Console.ReadLine());
Console.Write("Digite um número: ");
number2 = double.Parse(Console.ReadLine());

Console.WriteLine($"Soma: {number1 + number2}");
Console.WriteLine($"Subtração: {number1 - number2}");
Console.WriteLine($"Multiplicação: {number1 * number2}");
if (number2 > 0) 
{
    Console.WriteLine($"divisão: {(number1 / number2).ToString("F2")}");

}
else
{
    Console.WriteLine("Divisão por zero");
}


