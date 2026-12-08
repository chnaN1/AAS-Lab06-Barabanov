using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.WriteLine("Программа запущена");
        Console.WriteLine("Нажмите Enter, чтобы перейти к следующему шагу...");
        Console.ReadLine();

        Process process = Process.GetCurrentProcess();

        Console.WriteLine($"Имя процесса: {process.ProcessName}");
        Console.WriteLine($"PID: {process.Id}");
        Console.WriteLine($"Память по данным программы: {process.WorkingSet64 / 1024 / 1024} МБ");

        Console.WriteLine();
        Console.WriteLine("Нажмите Enter, чтобы начать вычисления...");
        Console.ReadLine();

        Console.WriteLine("Идёт вычисление, смотрите загрузку CPU в диспетчере задач");

        Stopwatch sw = Stopwatch.StartNew();
        long sum = 0;

        while (sw.ElapsedMilliseconds < 7000)
        {
            for (int i = 0; i < 100000; i++)
            {
                sum += i % 7;
            }
        }

        sw.Stop();

        Console.WriteLine($"Вычисления заняли: {sw.ElapsedMilliseconds} мс");
        Console.WriteLine($"Контрольная сумма: {sum}");
        Console.WriteLine();
        Console.WriteLine("Нажмите Enter, чтобы завершить программу...");
        Console.ReadLine();
    }
}
