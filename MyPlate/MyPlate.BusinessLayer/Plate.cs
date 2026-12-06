namespace MyPlate.BusinessLayer;

public class Plate
{
    public Plate(int type)
    {
        Type = type;
        switch (Type)
        {
            case 1:
                Name = "Margarita";
                Products = Product.MargaritaProducts;
                break;
            case 2:
                Name = "Pepperoni";
                Products = Product.PepperoniProducts;
                break;
            case 3:
                Name = "Vegetables";
                Products = Product.VegetablesProducts;
                break;
            default:
                Type = 0;
                break;
        }
    }
    public int Mass { get; set; }
    public int Type { get; set; }
    public Product[] Products { get; set; }
    public double Sum { get; set; }
    public string Name { get; set; }

    public void Calculate()
    {
        double sum = 0;
        for (int i = 0; i < Products.Length; i++)
        {
            double ratio = Products[i].ratio;
            double prodGram = Mass * ratio;
            double prodCal = prodGram / 100 * Products[i].caloriesInCommon;
            Products[i].calories = (int)Math.Round(prodCal, MidpointRounding.AwayFromZero);
            sum += prodCal;
        }

        Sum = Math.Round(sum, MidpointRounding.AwayFromZero);
    }
}