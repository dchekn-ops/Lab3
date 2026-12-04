using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Lab3
{
    internal class Program
    {

        static string author = "Чекин Д.";
        static string group = "6101";
        static string formula = "f = -4·sin³(3a) + √b / ln(b+2)";


        static double aVal = 0;
        static double bVal = 0;
        static double fVal = 0;
        static bool hasData = false;


        static string arrowState = "none";

        static Random rnd = new Random();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            bool run = true;
            string card = null;

            while (run)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine(" ЛАБОРАТОРНАЯ № 3 — «Отгадай ответ» + сортировки");
                Console.WriteLine("==========================================");
                Console.WriteLine(" 1 — Отгадай ответ   |  2 — Об авторе");
                Console.WriteLine(" 3 — Сортировка массива  |  4 — Выход");
                Console.WriteLine(" [↑] — формула | [↓] — автор | [↓↓] — выход");
                Console.WriteLine("==========================================");

                if (card != null)
                {
                    Console.WriteLine(card + "==========================================");
                }

                Console.Write(" Ваш выбор: ");
                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.D1 || key == ConsoleKey.NumPad1)
                {
                    PlayGame();
                    card = null;
                }
                else if (key == ConsoleKey.D2 || key == ConsoleKey.NumPad2)
                {
                    card = AuthorCard();
                }
                else if (key == ConsoleKey.D3 || key == ConsoleKey.NumPad3)
                {
                    RunSorting();
                    card = null;
                }
                else if (key == ConsoleKey.D4 || key == ConsoleKey.NumPad4)
                {
                    bool exit = ExitProgram();
                    if (exit)
                    {
                        run = false;
                    }
                }
                else if (key == ConsoleKey.UpArrow)
                {
                    arrowState = "func";
                    card = FuncCard();
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    if (arrowState == "author")
                    {
                        bool exit = ExitProgram();
                        if (exit)
                        {
                            run = false;
                        }
                    }
                    else
                    {
                        arrowState = "author";
                        card = AuthorCard();
                    }
                }
                else
                {
                    card = "Неизвестная команда.";
                }
            }

            Console.Clear();
            Console.WriteLine(@"
  ____   __   __ _____  _
 | __ )  \ \ / /| ____|| |
 |  _ \   \ V / |  _|  | |
 | |_) |   | |  | |___ |_|
 |____/    |_|  |_____|(_)
");
            Console.WriteLine(" Программа завершена. До новых встреч!");
            Console.ReadKey(true);
        }



        static bool ExitProgram()
        {
            Console.Clear();
            string conf = "";

            while (conf != "да" && conf != "нет")
            {
                Console.Write("Выйти? (да/нет): ");
                string input = Console.ReadLine();
                if (input == null)
                {
                    input = "";
                }
                conf = input.Trim().ToLower();

                if (conf != "да" && conf != "нет")
                {
                    Console.WriteLine("Ошибка: введите 'да' или 'нет'.");
                }
            }

            if (conf == "да")
            {
                return true;
            }
            return false;
        }


        static void PlayGame()
        {
            Console.Clear();
            Console.WriteLine("Игра «Отгадай ответ»");
            Console.WriteLine("Формула: " + formula);
            Console.WriteLine("");

            aVal = ReadAnyNumber("Введите a: ");
            bVal = ReadNonNegativeNumber("Введите b (b >= 0): ");

            fVal = ComputeFunction(aVal, bVal);
            hasData = true;

            Console.WriteLine("");
            Console.WriteLine("Значение вычислено. Угадайте его!");
            Console.WriteLine("");

            PlayGuessGame(fVal);
            Console.ReadKey(true);
        }

        static double ComputeFunction(double a, double b)
        {
            double sin = Math.Sin(3 * a);
            double part1 = -4 * Math.Pow(sin, 3);
            double part2 = Math.Sqrt(b) / Math.Log(b + 2);
            return part1 + part2;
        }

        static void PlayGuessGame(double correctAnswer)
        {
            int att = 3;
            bool won = false;

            while (att > 0 && !won)
            {
                string prompt = "Ваш ответ f (попыток: " + att + "): ";
                double guess = ReadAnyNumber(prompt);

                double roundGuess = Math.Round(guess, 2);
                double roundAnswer = Math.Round(correctAnswer, 2);

                if (roundGuess == roundAnswer)
                {
                    won = true;
                    Console.WriteLine("ПОБЕДА! f = " + correctAnswer.ToString("F2"));
                }
                else
                {
                    att = att - 1;
                    if (att == 0)
                    {
                        Console.WriteLine("ПРОИГРЫШ! Ответ: " + correctAnswer.ToString("F2"));
                    }
                    else
                    {
                        Console.WriteLine("Неверно! Попыток: " + att);
                    }
                }
            }
        }


        static double ReadAnyNumber(string prompt)
        {
            bool ok = false;
            double value = 0;

            while (!ok)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input == null)
                {
                    input = "";
                }
                input = input.Trim().Replace(',', '.');

                ok = double.TryParse(input, NumberStyles.Float,
                                     CultureInfo.InvariantCulture, out value);
                if (!ok)
                {
                    Console.WriteLine("Ошибка: введите число.");
                }
            }
            return value;
        }


        static double ReadNonNegativeNumber(string prompt)
        {
            bool done = false;
            double value = 0;

            while (!done)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input == null)
                {
                    input = "";
                }
                input = input.Trim().Replace(',', '.');

                bool ok = double.TryParse(input, NumberStyles.Float,
                                          CultureInfo.InvariantCulture, out value);
                if (!ok)
                {
                    Console.WriteLine("Ошибка: введите число.");
                }
                else if (value >= 0)
                {
                    done = true;
                }
                else
                {
                    Console.WriteLine("Ошибка: значение вне допустимой области.");
                }
            }
            return value;
        }


        static int ReadArrayLength()
        {
            string prompt = "Введите размер массива n (n > 0): ";
            bool done = false;
            int length = 0;

            while (!done)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input == null)
                {
                    input = "";
                }
                input = input.Trim().Replace(',', '.');

                double value;
                bool ok = double.TryParse(input, NumberStyles.Float,
                                          CultureInfo.InvariantCulture, out value);
                if (!ok)
                {
                    Console.WriteLine("Ошибка: введите число.");
                }
                else
                {
                    bool isInteger = value == Math.Floor(value);
                    bool inRange = Math.Abs(value) <= int.MaxValue;


                    if (isInteger && inRange && (int)value > 0)
                    {
                        length = (int)value;
                        done = true;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: длина массива должна быть целым числом больше 0.");
                    }
                }
            }
            return length;
        }


        static void RunSorting()
        {
            Console.Clear();
            Console.WriteLine("Сортировка массива: гномья и сортировка выбором");
            Console.WriteLine("");

            int n = ReadArrayLength();

            int[] original = CreateArray(n);
            int[] gnomeArr = CopyArray(original);
            int[] selectArr = CopyArray(original);

            PrintArray(original, "Исходный массив:");

            Stopwatch sw = Stopwatch.StartNew();
            int[] gnomeSorted = GnomeSort(gnomeArr);
            sw.Stop();
            long gnomeTicks = sw.Elapsed.Ticks;
            double gnomeMs = sw.Elapsed.TotalMilliseconds;

            sw = Stopwatch.StartNew();
            int[] selectSorted = SelectionSort(selectArr);
            sw.Stop();
            long selectTicks = sw.Elapsed.Ticks;
            double selectMs = sw.Elapsed.TotalMilliseconds;

            PrintArray(gnomeSorted, "Массив после гномьей сортировки:");
            PrintArray(selectSorted, "Массив после сортировки выбором:");

            Console.WriteLine("Время выполнения:");
            Console.WriteLine("  Гномья сортировка:    " + gnomeTicks + " тиков (~"
                              + gnomeMs.ToString("F4") + " мс)");
            Console.WriteLine("  Сортировка выбором:   " + selectTicks + " тиков (~"
                              + selectMs.ToString("F4") + " мс)");

            if (gnomeTicks < selectTicks)
            {
                Console.WriteLine("  => Гномья сортировка оказалась быстрее.");
            }
            else if (selectTicks < gnomeTicks)
            {
                Console.WriteLine("  => Сортировка выбором оказалась быстрее.");
            }
            else
            {
                Console.WriteLine("  => Время сортировок одинаковое.");
            }

            Console.WriteLine("");
            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey(true);
        }

        static int[] CreateArray(int length)
        {
            int[] arr = new int[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = rnd.Next(-100, 101);
            }
            return arr;
        }

        static int[] CopyArray(int[] source)
        {
            int[] copy = new int[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                copy[i] = source[i];
            }
            return copy;
        }

        static void PrintArray(int[] arr, string title)
        {
            Console.WriteLine(title);
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                return;
            }
            Console.WriteLine("  " + string.Join(", ", arr));
        }

        static int[] GnomeSort(int[] arr)
        {
            int i = 1;
            while (i < arr.Length)
            {
                if (i == 0 || arr[i - 1] <= arr[i])
                {
                    i++;
                }
                else
                {
                    int t = arr[i];
                    arr[i] = arr[i - 1];
                    arr[i - 1] = t;
                    i--;
                }
            }
            return arr;
        }

        static int[] SelectionSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[minIdx])
                    {
                        minIdx = j;
                    }
                }
                if (minIdx != i)
                {
                    int t = arr[i];
                    arr[i] = arr[minIdx];
                    arr[minIdx] = t;
                }
            }
            return arr;
        }


        static string AuthorCard()
        {
            string line = "+------------------------------------------+";
            string text = "";
            text = text + line + "\n";
            text = text + "| ОБ АВТОРЕ                                |" + "\n";
            text = text + line + "\n";
            text = text + "| " + author + ", " + group + "\n";
            text = text + line + "\n";
            return text;
        }

        static string FuncCard()
        {
            string line = "+------------------------------------------+";
            string text = "";
            text = text + line + "\n";
            text = text + "| ФУНКЦИЯ                                  |" + "\n";
            text = text + line + "\n";
            text = text + "| " + formula + "\n";
            if (hasData)
            {
                text = text + "| a = " + aVal + ", b = " + bVal + "\n";
                text = text + "| f = " + fVal.ToString("F2") + "\n";
            }
            else
            {
                text = text + "| Аргументы не введены." + "\n";
            }
            text = text + line + "\n";
            return text;
        }
    }
}