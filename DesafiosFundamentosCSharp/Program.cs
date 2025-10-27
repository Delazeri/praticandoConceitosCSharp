using System.Globalization;
using System.Text.RegularExpressions;

// 1. Saudação personalizada
Console.WriteLine("1. Saudação personalizada");
Console.WriteLine("Informe seu nome:");
string nomeEx1 = Console.ReadLine();
Console.WriteLine($"Olá, {nomeEx1}! Seja muito bem-vindo!");
Console.WriteLine(" ");

// 2. Concatenação de nome e sobrenome
Console.WriteLine("2. Concatenação de nome e sobrenome");
Console.WriteLine("Informe seu nome:");
string nomeEx2 = Console.ReadLine();
Console.WriteLine("Informe seu sobrenome:");
string sobrenome = Console.ReadLine();
Console.WriteLine(nomeEx2 + " " + sobrenome);
Console.WriteLine(" ");

// 3. Operações matemáticas
Console.WriteLine("3. Operações matemáticas");
Console.WriteLine("Informe o primeiro valor:");
double valor1 = Double.Parse(Console.ReadLine());
Console.WriteLine("Informe o segundo valor:");
double valor2 = Double.Parse(Console.ReadLine());

Console.WriteLine($"A soma entre esses dois número é: {valor1 + valor2}");
Console.WriteLine($"A subtração entre esses dois número é: {valor1 - valor2}");
Console.WriteLine($"A multiplicação entre esses dois número é: {valor1 * valor2}");
if (valor2 != 0)
{

    Console.WriteLine($"A divisão entre esses dois número é: {valor1 + valor2}");
}
Console.WriteLine($"A média entre esses dois número é: {valor1 % valor2}");
Console.WriteLine(" ");


// 4. Quantidade de caracteres de uma palavra
Console.WriteLine("4. Quantidade de caracteres de uma palavra");
Console.WriteLine("Informe uma palavra para saber a quantidade de caracteres dela: ");
string palavra = Console.ReadLine();
int numeroCaracteres = palavra.Length;
Console.WriteLine($"A palavra {palavra} possui {numeroCaracteres} caracteres");
Console.WriteLine(" ");

// 5. Validação de placa de carro
Console.WriteLine("5. Validação de placa de carro");
string padrao = @"^[A-Z]{3}\d[A-Z]\d{2}$";
string placa = Console.ReadLine();
bool eValido = Regex.IsMatch(placa, padrao);
if (eValido)
{
    Console.WriteLine($"A placa {placa} é válida");
}
else
{
    Console.WriteLine($"A placa {placa} não é válida");
}
Console.WriteLine(" ");

// 6. Formatação de datas
Console.WriteLine("6. Formatação de datas");
DateTime dataAtual = DateTime.Now;
CultureInfo culturaBr = new CultureInfo("pt-BR");

Console.WriteLine("Escolha o formato de data e hora:");
Console.WriteLine("1 - Formato completo (ex: segunda-feira, 27 de outubro de 2025 11:21:00)");
Console.WriteLine("2 - Apenas a data (ex: 27/10/2025)");
Console.WriteLine("3 - Apenas a hora (ex: 11:21:00)");
Console.WriteLine("4 - A data com o mês por extenso (ex: 27 de outubro de 2025)");
Console.Write("Digite sua escolha (1, 2, 3 ou 4): ");
string escolha = Console.ReadLine();

switch (escolha)
{
    case "1":
        string formatoCompleto = dataAtual.ToString("F", culturaBr);
        Console.WriteLine(formatoCompleto);
        break;

    case "2":
        string apenasData = dataAtual.ToString("dd/MM/yyyy");
        Console.WriteLine(apenasData);
        break;

    case "3":
        string apenasHora = dataAtual.ToString("HH:mm:ss");
        Console.WriteLine(apenasHora);
        break;

    case "4":
        string dataPorExtenso = dataAtual.ToString("dd 'de' MMMM 'de' yyyy", culturaBr);
        Console.WriteLine(dataPorExtenso);
        break;

    default:
        Console.WriteLine("Opção inválida. Por favor, reinicie o programa e selecione uma das opções válidas.");
        break;
}
