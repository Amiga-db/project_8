using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lub8
{
    using System;

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // текстова інформація
            Console.WriteLine("Лабораторна робота №8\nТема роботи: Одновимірні масиви. Принципи обробки даних у масивах.\n");
            Console.WriteLine("Варіант №32\nДано масив чисел із 17 елементів. Знайти, скільки в ньому однакових сусідніх елементів.");
            Console.WriteLine("\nВиконав студент БІП1-25\nФризько Денис");
            
            while (true) // цикл while (true) виконується весь час до команди break
            {
                Console.WriteLine("\n------------ -------------- --------------\n");
                int N = 17; // розмір масиву 17 згідно завдання

                // оголошуємо масив розміру який задано через консоль
                int[] numbers = new int[N]; 

                // оголошуємо генератор випадкових чисел
                Random rnd = new Random();

                // цикл по масиву
                for (int i = 0; i < N; i++)
                {
                    numbers[i] = rnd.Next(-25, 26); // 26 - верхня границя не входить
                }

                // виведення масиву
                Console.WriteLine($"Масив із {N} випадкових чисел: ");
                foreach (int item in numbers)
                Console.Write(item + " ");

                int count = 0; // задаємо лічильник для підрахування кількості сусідніх елементів
                string compare = ""; // задаємо змінну для виведення результату порівняння

                Console.WriteLine($"\n\nПорівнюємо сусідні елеменнти:");
                // Перевіряємо сусідні елементи
                for (int i = 0; i < N - 1; i++)
                {
                    if (numbers[i] == numbers[i + 1]) { 
                        count += 1;
                        compare = "однакові";
                    } else
                    {
                        compare = "різні";
                    }

                    // виведення перевірка кожної пари сусудніх елементів
                    Console.WriteLine($"{i + 1} пара: {numbers[i]} та {numbers[i + 1]} - {compare}");
                }

                // виведення лічильника із к-стю
                Console.WriteLine($"\nКількість однакових сусідніх елементів масиву: {count}");

                // рестарт масиву
                Console.WriteLine($"\nЗгенерувати новий масив? [ 1-Так / Інше значення-Ні ]");
                Console.Write("Ваша відповідь: ");
                string restart = Console.ReadLine();

                if (restart == "1") {
                    continue;
                } else
                {
                    break;
                }
            }
        }
    }

}
