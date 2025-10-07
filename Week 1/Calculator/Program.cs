using System;

class Calculation
{
    static void Main(string[] args)
    {
        Console.WriteLine("Калькулятор");

        bool calculatorWorking = true;

        while (calculatorWorking)
        {
            try
            {
                string comment;

                comment = "Введите первое число:";
                double firstNumber = GetNumber(comment);

                comment = "Введите операцию:";
                char operation = GetOperation(comment);

                comment = "Введите второе число:";
                double secondNumber = GetNumber(comment);

                Console.WriteLine("Результат:");
                double result = GetResult(firstNumber, secondNumber, operation);
                Console.WriteLine(result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Ошибка: Деление на ноль невозможно");
            }

            while (true)
            {
                Console.WriteLine("Хотите выполнить еще одну операцию?(да/нет):");
                string answer = Console.ReadLine();

                if (answer == "да") 
                {
                    calculatorWorking = true;
                    break;
                }
                    
                else if (answer == "нет")
                {
                    calculatorWorking = false;
                    break;
                }
                    
                else
                    Console.WriteLine("Напишите да или нет");
            }
        }

    }

    static double GetNumber(string comment)
    {
        while (true)
        {
            string input;

            Console.WriteLine(comment);

            input = Console.ReadLine();

            try
            {
                double number = double.Parse(input);
                return number;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введите корректное число!");
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Ошибка: Пустой ввод! Введите число.");
            }
        }
    }

    static char GetOperation(string comment)
    {
        while (true)
        {
            char[] operations = { '+', '-', '/', '*' };
            string input;

            Console.WriteLine(comment);

            input = Console.ReadLine();

            if (!string.IsNullOrEmpty(input) && operations.Contains(input[0]))
            {
                return input[0];
            }
            else
            {
                Console.WriteLine("Ошибка: Нет такой операции");
            }
        }
    }

    static double GetResult(double firstNumber, double secondNumber, char operation)
    {
        switch (operation)
        {
            case '+':
                return firstNumber + secondNumber;
            case '-':
                return firstNumber - secondNumber;
            case '*':
                return firstNumber * secondNumber;
            case '/':
                return secondNumber != 0 ? firstNumber / secondNumber : throw new DivideByZeroException();
            default:
                throw new InvalidOperationException($"Недопустимая операция: {operation}");
        }
    }

}
