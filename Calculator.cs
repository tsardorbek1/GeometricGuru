//Console.WriteLine("Uzunligni kiriting? ");
//string uzunlik = Console.ReadLine();
//int uzunligi = Convert.ToInt32(uzunlik);
//Console.WriteLine("Balandligni kiriting? ");
//string balandlik = Console.ReadLine();
//int balandligi = Convert.ToInt32(balandlik);
//int yuza = uzunligi * balandligi;
//Console.WriteLine("Yuza:" + yuza );


Console.WriteLine("=== Geometry Guru Calculator ===");
Console.WriteLine("1. Qo‘shish (+)");
Console.WriteLine("2. Ayirish (-)");
Console.WriteLine("3. Ko‘paytirish (*)");
Console.WriteLine("4. Bo‘lish (/)");

Console.Write("Amalni tanlang (1-4): ");
string choice = Console.ReadLine();

Console.Write("Birinchi sonni kiriting: ");
bool num1Valid = double.TryParse(Console.ReadLine(), out double num1);

Console.Write("Ikkinchi sonni kiriting: ");
bool num2Valid = double.TryParse(Console.ReadLine(), out double num2);

if (!num1Valid || !num2Valid)
{
    Console.WriteLine("Iltimos, to‘g‘ri son kiriting!");
    return;
}

switch (choice)
{
    case "1":
        Console.WriteLine($"Natija: {num1 + num2}");
        break;

    case "2":
        Console.WriteLine($"Natija: {num1 - num2}");
        break;

    case "3":
        Console.WriteLine($"Natija: {num1 * num2}");
        break;

    case "4":
        if (num2 == 0)
        {
            Console.WriteLine("0 ga bo‘lish mumkin emas!");
        }
        else
        {
            Console.WriteLine($"Natija: {num1 / num2}");
        }
        break;

    default:
        Console.WriteLine("Noto‘g‘ri tanlov!");
        break;
}