using Cli.Demos;

bool useFile = args.Contains("--file");

if (args.Contains("--lab4"))
{
    Lab4Demo.Run();
}
else if (args.Contains("--lab5"))
{
    Lab5Demo.Run(useFile);
}
else if (args.Contains("--lab6"))
{
    Lab6Demo.Run(useFile);
}
else if (args.Contains("--lab7"))
{
    Lab7Demo.Run(useFile);
}
else if (args.Contains("--lab8"))
{
    await Lab8Demo.RunAsync();
}
else
{
    Console.WriteLine("=== CrossApp: демонстрація лабораторних робіт ===");
    Console.WriteLine();
    Console.WriteLine("Доступні режими:");
    Console.WriteLine("--lab4       Лабораторна робота №4");
    Console.WriteLine("--lab5       Лабораторна робота №5");
    Console.WriteLine("--lab6       Лабораторна робота №6");
    Console.WriteLine("--lab7       Лабораторна робота №7");
    Console.WriteLine("--lab8       Лабораторна робота №8");
    Console.WriteLine("--file       Використовувати файлове сховище (ЛР5–ЛР7)");
    Console.WriteLine();
    Console.WriteLine("Без параметрів запускається демонстрація ЛР5.");
    Lab5Demo.Run(useFile);
}
