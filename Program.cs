namespace SFCalc_NineMIceDota2Jagermaster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в SFcalc!");

            bool continueCalculating = true;

            while (continueCalculating)
            {
                try
                {
                    Console.WriteLine("\nВыберите действие:");
                    Console.WriteLine("1. Сложение (+)");
                    Console.WriteLine("2. Вычитание (-)");
                    Console.WriteLine("3. Умножение (*)");
                    Console.WriteLine("4. Деление (/)");
                    Console.WriteLine("5. Корень (sqrt)");
                    Console.WriteLine("6. Степень (**)");
                    Console.WriteLine("0. Выход");

                    Console.Write("\nВаш выбор: ");
                    string choice = Console.ReadLine();

                    if (choice == "0")
                    {
                        continueCalculating = false;
                        Console.WriteLine("\nДо свидания!");
                        break;
                    }

                    double result = 0;
                    double firstNumber = 0;
                    double secondNumber = 0;

                    switch (choice)
                    {
                        case "1":
                            firstNumber = GetNumber("\nВведите первое число: ");
                            secondNumber = GetNumber("Введите второе число: ");
                            result = firstNumber + secondNumber;
                            Console.WriteLine($"Результат: {Math.Round(result, 2)}");
                            break;

                        case "2":
                            firstNumber = GetNumber("\nВведите первое число: ");
                            secondNumber = GetNumber("Введите второе число: ");
                            result = firstNumber - secondNumber;
                            Console.WriteLine($"Результат: {Math.Round(result, 2)}");
                            break;

                        case "3":
                            firstNumber = GetNumber("\nВведите первое число: ");
                            secondNumber = GetNumber("Введите второе число: ");
                            result = firstNumber * secondNumber;
                            Console.WriteLine($"Результат: {Math.Round(result, 2)}");
                            break;

                        case "4":
                            firstNumber = GetNumber("\nВведите первое число: ");
                            secondNumber = GetNumber("Введите второе число: ");

                            if (secondNumber == 0)
                            {
                                Console.WriteLine("\nОшибка: Деление на 0 нельзя.");
                            }
                            else
                            {
                                result = firstNumber / secondNumber;
                                Console.WriteLine($"Результат: {Math.Round(result, 2)}");
                            }
                            break;

                        case "5":
                            firstNumber = GetNumber("\nВведите число: ");

                            if (firstNumber < 0)
                            {
                                Console.WriteLine("\nОшибка: Нельзя извлечь корень из отрицательного числа.");
                            }
                            else
                            {
                                result = Math.Sqrt(firstNumber);
                                Console.WriteLine($"Результат: {Math.Round(result, 2)}");
                            }
                            break;

                        case "6":
                            firstNumber = GetNumber("Введите число: ");
                            secondNumber = GetNumber("Введите степень: ");
                            result = Math.Pow(firstNumber, secondNumber);
                            Console.WriteLine($"Результат: {Math.Round(result, 2)}");
                            break;

                        default:
                            Console.WriteLine("\nОшибка: Неизвестный знак.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nОшибка: {ex.Message}");
                }

                while(continueCalculating)
                {
                    Console.Write("\nХотите продолжить? (y/n): ");
                    string continueChoice = Console.ReadLine();
                    if (continueChoice == "y" || continueChoice == "Y")
                    {
                        continueCalculating = true;
                        break;
                    }
                    else if (continueChoice == "n" ||  continueChoice == "N") 
                    { 
                        continueCalculating = false; 
                    }
                    else
                    {
                        Console.WriteLine("\nНет такого варианта");
                    }
                }
            }
        }

        static double GetNumber(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    string input = Console.ReadLine();
                    return Convert.ToDouble(input);
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nОшибка: Введено не число. Попробуйте снова.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nОшибка: {ex.Message}. Попробуйте снова.");
                }
            }
        }
    }
}
