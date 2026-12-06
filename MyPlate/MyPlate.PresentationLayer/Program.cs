using System;
using MyPlate.BusinessLayer;

namespace MyPlate.PresentationLayer;

class Program
{
    static void Main(string[] args)
    {
        string goodbyeMessage = "До встречи! Обращайтесь)";

        while (true)
        {
            ChoosePizzaMessage();
            bool needRestart = false;
            int type = Convert.ToInt32(Console.ReadLine());
            Plate plate = new Plate(type);
            Console.WriteLine(plate.Name);

            if (plate.Type == 0)
            {
                Console.WriteLine("Такой пиццы нет :(");
                needRestart = true;
            }
            if (plate.Type == -1)
            {
                Console.WriteLine(goodbyeMessage);
                break;
            }

            if (needRestart)
            {
                continue;
            }

            Console.WriteLine("Введите вес блюда: ");
            Console.WriteLine("––––––––––––");
            Console.WriteLine("-1 — Отмена");
            plate.Mass = Convert.ToInt32(Console.ReadLine());
            if (plate.Mass == -1)
            {
                Console.WriteLine(goodbyeMessage);
                break;
            }

            while (plate.Mass <= 0)
            {
                Console.WriteLine("Введите массу больше нуля");
                plate.Mass = Convert.ToInt32(Console.ReadLine());
            }

            plate.Calculate();
            WriteCalories(plate);
            Console.WriteLine();
        }
    }

    static void ChoosePizzaMessage()
    {
        Console.WriteLine("Выберите пиццу: ");
        Console.WriteLine("1 — Маргарита");
        Console.WriteLine("2 — Пепперони");
        Console.WriteLine("3 — Овощная");
        Console.WriteLine("––––––––––––");
        Console.WriteLine("-1 — Отмена");
    }

    static void WriteCalories(Plate plate)
    {
        for (int i = 0; i < plate.Products.Length; i++)
        {
            Console.Write($"Всего калорий в {plate.Products[i].name}: ");
            Console.WriteLine(plate.Products[i].calories);
        }

        Console.Write($"Всего калорий в {plate.Name} ");
        Console.WriteLine(plate.Sum);
    }
}