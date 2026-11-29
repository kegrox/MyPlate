namespace MyPlate.BusinessLayer;

public class Plate
{
    public string name;
    public int mass;
    public int type;
    public Product[] products;
    public double sum;

    public void Calculate()
    {
        double sum = 0;
        for (int i = 0; i < products.Length; i++)
        {
            double ratio = products[i].ratio;
            double prodGram = mass * ratio;
            double prodCal = prodGram / 100 * products[i].caloriesInCommon;
            products[i].calories = (int)Math.Round(prodCal, MidpointRounding.AwayFromZero);
            sum += prodCal;
        }

        this.sum = Math.Round(sum, MidpointRounding.AwayFromZero);
    }
}