class PriceComputationService
{
    public static PriceComputationService Instance = new PriceComputationService();

    public bool SpecialOfferTwentyPercentOff;
    public bool SpecialOfferThreeForTwo;

    public double ComputeOrderPrice(Order order)
    {
        double totalPrice = 0;
        foreach (var pizza in order.Pizzas)
        {
            totalPrice += ComputePizzaPrice(pizza);
        }

        if (SpecialOfferTwentyPercentOff)
            totalPrice *= 0.8;

        if (SpecialOfferThreeForTwo && order.Pizzas.Count == 3)
        {
            double cheapestPrice = order.Pizzas.Min(p => ComputePizzaPrice(p));
            totalPrice -= cheapestPrice;
        }

        return totalPrice;
    }

    private double ComputePizzaPrice(Pizza pizza)
    {
        double base_price;
        if (pizza.Ingredients[0] == Ingredient.FamilyDough)
            base_price = 9.50;
        else if (pizza.Ingredients[0] == Ingredient.PartyDough)
            base_price = 12.50;
        else
            base_price = 8.50;

        return base_price + (pizza.Ingredients.Count() - 1) * 1.20;
    }
}
