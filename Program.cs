//laba3
using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        bool viyti = false;
        while (!viyti)
        {
            int a;
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1. Отгадайте ответ");
            Console.WriteLine("2. Информация об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Выход");

            a = Proverkaint();
            switch (a)
            {
                case 1:
                    RunUgadayka();
                    break;
                case 2:
                    Console.WriteLine("Ярчук Лев Сергеевич, группа номер: 6105-090301");
                    break;
                case 3:
                    RunSortirovka();
                    break;
                case 4:
                    viyti = Vihod(viyti);
                    break;
                default:
                    Console.WriteLine("Введите число от 1 до 4");
                    break;
            }
        }
    }

    static void RunUgadayka()
    {
        double a = VvodA();
        double b = VvodB();
        double otvet = VychislenieFunktsii(a, b);
        IgrovoyProtsess(otvet);
    }

    static double VvodA()
    {
        Console.Write("Введите переменную a: ");
        return Proverkadouble();
    }

    static double VvodB()
    {
        double b;
        do
        {
            Console.Write("Введите переменную b: ");
            b = Proverkadouble();
            if (Math.Cos(b) < 0)
            {
                Console.WriteLine("Число не соответствует, введите другое");
            }
        }
        while (Math.Cos(b) < 0);
        return b;
    }

    static double VychislenieFunktsii(double a, double b)
    {
        const double p = Math.PI;
        double scobki = 3.0 * p / 4.0 + a / 3.0;
        double sinKv = Math.Pow(Math.Sin(scobki), 2);
        double cosKr = Math.Sqrt(Math.Cos(b));
        return sinKv + cosKr;
    }

    static void IgrovoyProtsess(double otvet)
    {
        int n = 3;
        bool w = false;
        while (n > 0 && !w)
        {
            Console.WriteLine("Введите предполагаемый ответ с точностью 2 знака после запятой:");
            double c = Proverkadouble();
            n--; // Уменьшаем количество попыток

            if (Math.Round(c, 2) == Math.Round(otvet, 2))
            {
                Console.WriteLine("Вы победили!!!!");
                Console.WriteLine($"Ответ: {Math.Round(otvet, 2)}");
                w = true;
            }
            else
            {
                Console.WriteLine("Ответ неверный");
                Console.WriteLine($"Осталось попыток: {n}");
            }
        }
        if (n == 0 && !w)
        {
            Console.WriteLine($"Вы проиграли(((, вот правильный ответ: {Math.Round(otvet, 2)}, возвращение в меню");
        }
    }

    static void RunSortirovka()
    {
        int size = VvodDlinyMassiva();
        int[] originalArray = SozdatMassiv(size);

        Console.WriteLine("\nИсходный массив:");
        VyvestiMassiv(originalArray);

        int[] arrayGnome = klonirovatMassiv(originalArray);
        int[] arrayShaker = klonirovatMassiv(originalArray);

        Stopwatch sw1 = Stopwatch.StartNew();
        arrayGnome = GnomiyaSortirovka(arrayGnome);
        sw1.Stop();

        Stopwatch sw2 = Stopwatch.StartNew();
        arrayShaker = SortirovkaPeremeshivaniem(arrayShaker);
        sw2.Stop();

        Console.WriteLine("\nРезультат гномьей сортировки:");
        VyvestiMassiv(arrayGnome);
        Console.WriteLine($"Время выполнения (Гномья): {sw1.Elapsed.TotalMilliseconds:F2} мс");

        Console.WriteLine("\nРезультат сортировки перемешиванием:");
        VyvestiMassiv(arrayShaker);
        Console.WriteLine($"Время выполнения (Перемешиванием): {sw2.Elapsed.TotalMilliseconds:F2} мс");
    }

    static int VvodDlinyMassiva()
    {
        int size;
        do
        {
            Console.Write("Введите размер массива (больше 0): ");
            size = Proverkaint();
            if (size <= 0)
            {
                Console.WriteLine("Ошибка: длина массива должна быть больше 0.");
            }
        } while (size <= 0);
        return size;
    }

    static int[] SozdatMassiv(int size)
    {
        int[] arr = new int[size];
        Random rand = new Random();
        for (int i = 0; i < size; i++)
        {
            arr[i] = rand.Next(-100, 100);
        }
        return arr;
    }

    static int[] klonirovatMassiv(int[] source)
    {
        int[] clone = new int[source.Length];
        Array.Copy(source, clone, source.Length);
        return clone;
    }

    static void VyvestiMassiv(int[] arr)
    {
        if (arr.Length > 10)
        {
            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
        }
        else
        {
            Console.WriteLine(string.Join(", ", arr));
        }
    }

    static int[] GnomiyaSortirovka(int[] arr)
    {
        int index = 0;
        while (index < arr.Length)
        {
            if (index == 0 || arr[index] >= arr[index - 1])
            {
                index++;
            }
            else
            {
                int temp = arr[index];
                arr[index] = arr[index - 1];
                arr[index - 1] = temp;
                index--;
            }
        }
        return arr;
    }

    static int[] SortirovkaPeremeshivaniem(int[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left <= right)
        {
            for (int i = left; i < right; i++)
            {
                if (arr[i] > arr[i + 1])
                {
                    int temp = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = temp;
                }
            }
            right--;

            for (int i = right; i > left; i--)
            {
                if (arr[i - 1] > arr[i])
                {
                    int temp = arr[i - 1];
                    arr[i - 1] = arr[i];
                    arr[i] = temp;
                }
            }
            left++;
        }
        return arr;
    }

    static int Proverkaint()
    {
        uint zn;
        while (!uint.TryParse(Console.ReadLine(), out zn))
        {
            Console.WriteLine("Ошибка ввода, введено не число");
        }
        return (int)zn;
    }

    static double Proverkadouble()
    {
        double ch;
        while (!double.TryParse(Console.ReadLine(), out ch))
        {
            Console.WriteLine("Ошибка ввода, введено не число");
        }
        return ch;
    }

    static bool Vihod(bool viyti)
    {
        Console.WriteLine("Вы точно хотите выйти? Если да, введите д, если нет, введите н");
        string ch = "";
        while (ch != "н" && ch != "д")
        {
            ch = Console.ReadLine();
            if (ch == "д")
            {
                viyti = true;
            }
            else if (ch == "н")
            {
                viyti = false;
            }
            else
            {
                Console.WriteLine("Выберете из предложенного");
            }
        }
        return viyti;
    }
}