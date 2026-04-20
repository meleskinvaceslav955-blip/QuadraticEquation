using task1;

class Program
{
    static double ReadDouble(string prompt)
    {
        double result;
        bool success;

        Console.WriteLine(prompt);

        do
        {
            success = double.TryParse(Console.ReadLine(), out result);
            if (!success)
            {
                Console.WriteLine("Неверно введено значение, пожалуйста, повторите:");
                success = false;
            }
        } while (!success);

        return result;
    }
    static int ReadInt(string prompt)
    {
        int result;
        bool success;

        Console.WriteLine(prompt);

        do
        {
            success = int.TryParse(Console.ReadLine(), out result);
            if (!success)
            {
                Console.WriteLine("Неверно введено значение, пожалуйста, повторите:");
                success = false;
            }
        } while (!success);

        return result;
    }
    static void Main()
    {
        double a = ReadDouble("Введите коэффицент a");
        double b = ReadDouble("Введите коэффицент b");
        double c = ReadDouble("Введите коэффицент c");

        QuadraticEquation quadraticEquation = new QuadraticEquation(a, b, c);

        while (true)
        {
            Console.Clear();
            Console.WriteLine(quadraticEquation.ShowQuadraticEquation());

            Console.WriteLine("\n1.Найти корни" +
                "\n2.Прибавить другой многочлен " +
                "\n3.Отнять другой многочлен" +
                "\n4.инкремент" +
                "\n5.декремент" +
                "\n6.Умножить на число" +
                "\n7.Поделить на число" +
                "\n8.Есть ли корни" +
                "\n9.Сравнить с другим многочленом" +
                "\n10.Преобразовать число в многочлен и назад" +
                "\nВыход - любое другое число");
            int choice = ReadInt("\nВаш выбор");

            switch (choice)
            {
                case 1:
                    {
                        (bool result, double? x1, double? x2) = quadraticEquation.FindRoots();
                        Console.WriteLine((result == true ? x2==null? x1 == null ? "Бесконечно много решений" : 
                            $"\nx = {x1}" : $"\nx1 = {x1}\nx2 = {x2}" :"\nКорней нет"));
                        break;
                    }
                case 2:
                    {
                        double aNew = ReadDouble("Введите коэффицент а");
                        double bNew = ReadDouble("Введите коэффицент b");
                        double cNew = ReadDouble("Введите коэффицент c");

                        QuadraticEquation quadraticEquationNew = new QuadraticEquation(aNew, bNew, cNew);
                        Console.WriteLine(quadraticEquationNew.ShowQuadraticEquation());
                        quadraticEquation += quadraticEquationNew;
                        Console.WriteLine($"Результат - {quadraticEquation.ShowQuadraticEquation()}"); break;
                    }
                case 3:
                    {
                        double aNew = ReadDouble("Введите коэффицент а");
                        double bNew = ReadDouble("Введите коэффицент b");
                        double cNew = ReadDouble("Введите коэффицент c");

                        QuadraticEquation quadraticEquationNew = new QuadraticEquation(aNew, bNew, cNew);
                        Console.WriteLine(quadraticEquationNew.ShowQuadraticEquation());
                        quadraticEquation -= quadraticEquationNew;
                        Console.WriteLine($"Результат - {quadraticEquation.ShowQuadraticEquation()}"); break;
                    }
                case 4:
                    {
                        quadraticEquation++;
                        Console.WriteLine($"Результат - {quadraticEquation.ShowQuadraticEquation()}"); break;
                    }
                case 5:
                    {
                        quadraticEquation--;
                        Console.WriteLine($"Результат - {quadraticEquation.ShowQuadraticEquation()}"); break;
                    }
                case 6:
                    {
                        double n = ReadDouble("Введите число, на которое хотите умножить");
                        quadraticEquation *= n;
                        break;
                    }
                case 7:
                    {
                        double n = ReadDouble("Введите число, на которое хотите поделить(не 0)");
                        if (n == 0)
                        {
                            Console.WriteLine("Операция не проводится с 0");
                            break;
                        }
                        quadraticEquation /= n;
                        break;
                    }
                    case 8:
                    {
                        if (quadraticEquation)
                            Console.WriteLine("Корни есть");
                        else
                            Console.WriteLine("Корней нет");
                        break;
                    }
                case 9:
                    {
                        double aNew = ReadDouble("Введите коэффицент а");
                        double bNew = ReadDouble("Введите коэффицент b");
                        double cNew = ReadDouble("Введите коэффицент c");

                        QuadraticEquation quadraticEquationNew = new QuadraticEquation(aNew, bNew, cNew);
                        Console.WriteLine(quadraticEquationNew.ShowQuadraticEquation());

                        if (quadraticEquation == quadraticEquationNew)
                            Console.WriteLine("Многочлены совпадают");
                        else
                            Console.WriteLine("Многочлены не совпадают");
                        break;
                    }
                case 10:
                    {
                        double aNew = ReadDouble("Введите коэффицент а(не 0)");
                        QuadraticEquation quadraticEquationNew = (QuadraticEquation)aNew;
                        Console.WriteLine($"Преобразование в многочлен - {quadraticEquationNew.ShowQuadraticEquation()}");
                        Console.WriteLine($"Преобразование назад в число - {(double)aNew}");
                        break;
                    }
                    default:return;
            }
            Console.WriteLine("Нажмите любую клавишу, чтобы выйти в меню");
            Console.ReadLine();
        }
    }
}