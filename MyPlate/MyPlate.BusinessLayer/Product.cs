namespace MyPlate.BusinessLayer;

public class Product
{
    public string name;
    public int caloriesInCommon;
    public double ratio;
    public int calories;

    public static Product[] MargaritaProducts = new Product[]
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

    public static Product[] PepperoniProducts = new Product[]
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

    public static Product[] VegetablesProducts = new Product[]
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
}