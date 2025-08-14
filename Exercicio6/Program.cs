using System.Globalization;

DateTime agora = DateTime.Now;

Console.WriteLine($"Formato completo: {agora.ToString("dddd, dd 'de' MMMM 'de' yyyy HH:mm:ss", new CultureInfo("pt-BR"))}");
Console.WriteLine($"Apenas data: {agora.ToString("dd/MM/yyyy")}");
Console.WriteLine("Apenas hora (24h): " + agora.ToString("HH:mm:ss"));
Console.WriteLine("Data com mês por extenso: " + agora.ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("pt-BR")));
