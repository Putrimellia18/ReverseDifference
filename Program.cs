Console.Write("Masukkan angka: ");

string input = "";
ConsoleKeyInfo keyInfo;

while (true)
{
    keyInfo = Console.ReadKey(intercept: true);

    if (keyInfo.Key == ConsoleKey.Enter)
    {
        Console.WriteLine();
        break;
    }

    if (char.IsDigit(keyInfo.KeyChar))
    {
        input += keyInfo.KeyChar;
        Console.Write(keyInfo.KeyChar);
    }

    if (keyInfo.Key == ConsoleKey.Backspace && input.Length > 0)
    {
        input = input.Substring(0, input.Length - 1);

        Console.Write("\b \b");
    }
}

var reverse = string.Empty;
for (int i = input.Length - 1; i >= 0; i--)
{
    reverse += input[i];
}

if (reverse[0] == '0')
{
    reverse = reverse.Substring(1);
}

var diff = Math.Abs(int.Parse(input) - int.Parse(reverse));
Console.WriteLine($"Hasil pembalikan: {reverse} dan Nilai perbedaan : {diff}");