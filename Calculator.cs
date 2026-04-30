//Console.WriteLine("Uzunligni kiriting? ");
//string uzunlik = Console.ReadLine();
//int uzunligi = Convert.ToInt32(uzunlik);
//Console.WriteLine("Balandligni kiriting? ");
//string balandlik = Console.ReadLine();
//int balandligi = Convert.ToInt32(balandlik);
//int yuza = uzunligi * balandligi;
//Console.WriteLine("Yuza:" + yuza );


Console.Write("Uzunligini kiriting: ");
int uzunligi = int.Parse(Console.ReadLine());

Console.Write("Balandligini kiriting: ");
int balandligi = int.Parse(Console.ReadLine());

int yuza = uzunligi * balandligi;

Console.WriteLine("Yuza: " + yuza);