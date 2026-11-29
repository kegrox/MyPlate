using System;
using MyPlate.BusinessLayer;

namespace MyPlate.PresentationLayer;

class Program
{
    static void Main(string[] args)
    {
        string goodbyeMessage = "До встречи! Обращайтесь)";
        Plate plate = new Plate();
        var margaritaProducts = new Product[]
        {
            new()
            {
                name = "cheese",
                caloriesInCommon = CaloriesData.Cheese,
                ratio = RatioData.Cheese,
            },
            new()
            {
                name = "dough",
                caloriesInCommon = CaloriesData.Dough,
                ratio = RatioData.Dough,
            },
            new()
            {
                name = "tomato",
                caloriesInCommon = CaloriesData.Tomato,
                ratio = RatioData.Tomato,
            }
        };
        Product[] pepperoniProducts = new Product[]
        {
            new()
            {
                name = "cheese",
                caloriesInCommon = CaloriesData.Cheese,
                ratio = RatioData.Cheese,
            },
            new()
            {
                name = "dough",
                caloriesInCommon = CaloriesData.Dough,
                ratio = RatioData.Dough,
            },
            new()
            {
                name = "pepperoni",
                caloriesInCommon = CaloriesData.Pepperoni,
                ratio = RatioData.Pepperoni,
            }
        };
        Product[] vegetablesProducts = new Product[]
        {
            new()
            {
                name = "cheese",
                caloriesInCommon = CaloriesData.Cheese,
                ratio = RatioData.Cheese,
            },
            new()
            {
                name = "dough",
                caloriesInCommon = CaloriesData.Dough,
                ratio = RatioData.Dough,
            },
            new()
            {
                name = "bolgarian pepper",
                caloriesInCommon = CaloriesData.BolgarianPepper,
                ratio = RatioData.BolgarianPepper,
            }
        };
        while (true)
        {
            ChoosePizzaMessage();
            bool needRestart = false;
            plate.type = Convert.ToInt32(Console.ReadLine());
            switch (plate.type)
            {
                case 1:
                    plate.name = "Margarita";
                    plate.products = margaritaProducts;
                    break;
                case 2:
                    plate.name = "Pepperoni";
                    plate.products = pepperoniProducts;
                    break;
                case 3:
                    plate.name = "Vegetables";
                    plate.products = vegetablesProducts;
                    break;
                default:
                    Console.WriteLine("Такой пиццы нет :(");
                    needRestart = true;
                    break;
            }

            if (plate.type == -1)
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
            plate.mass = Convert.ToInt32(Console.ReadLine());
            if (plate.mass == -1)
            {
                Console.WriteLine(goodbyeMessage);
                break;
            }

            while (plate.mass <= 0)
            {
                Console.WriteLine("Введите массу больше нуля");
                plate.mass = Convert.ToInt32(Console.ReadLine());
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
        for (int i = 0; i < plate.products.Length; i++)
        {
            Console.Write($"Всего калорий в {plate.products[i].name}: ");
            Console.WriteLine(plate.products[i].calories);
        }

        Console.Write($"Всего калорий в {plate.name} ");
        Console.WriteLine(plate.sum);
    }
}