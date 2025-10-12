using System;
using System.Threading;
using System.Threading.Tasks;

class Asynchrony
{
    static async Task Main(string[] args)
    {
        SyncProcessing();
         await AsyncProcessing();

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    static string ProcessData(string dataName)
    {
        Console.WriteLine($"Обработка {dataName}");

        Thread.Sleep(3000);

        string result = $"Обработка {dataName} завершена за 3 секунды";
        return result;
    }

    static async Task<string> ProcessDataAsync(string dataName)
    {
        Console.WriteLine($"Обработка {dataName}");

        await Task.Delay(3000);

        string result = $"Обработка {dataName} завершена за 3 секунды";
        return result;
    }

    static void SyncProcessing()
    {
        Console.WriteLine("Синхронная обработка:");
        ShowTime("Начало");

        string resultOne = ProcessData("файл 1");
        Console.WriteLine(resultOne);

        string resultTwo = ProcessData("файл 2");
        Console.WriteLine(resultTwo);

        string resultThree = ProcessData("файл 3");
        Console.WriteLine(resultThree);

        ShowTime("Конец синхронной обработки");
    }

    static async Task AsyncProcessing()
    {
        Console.WriteLine("Асинхронная обработка:");
        ShowTime("Начало");

        Task<string> taskOne = ProcessDataAsync("файл 1");
        Task<string> taskTwo = ProcessDataAsync("файл 2");
        Task<string> taskThree = ProcessDataAsync("файл 3");

        await Task.WhenAll(taskOne, taskTwo, taskThree);

        Console.WriteLine(await taskOne);
        Console.WriteLine(await taskTwo);
        Console.WriteLine(await taskThree);

        ShowTime("Конец асинхронной обработки");
    }

    static void ShowTime(string message)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {message}");
    }
}