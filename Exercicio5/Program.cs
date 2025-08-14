using System.Text.RegularExpressions;
Console.Write("Digite a placa: ");
string placa = Console.ReadLine();
bool verificado = Regex.IsMatch(placa, @"^[a-zA-Z]{3}[0-9]{4}$");
Console.WriteLine(verificado);
