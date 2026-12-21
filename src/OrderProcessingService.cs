class OrderProcessingService
{
    public void ProcessOrder(Order order, string deliveryAddress)
    {
        foreach (var pizza in order.Pizzas)
        {
            foreach (var ingredient in pizza.Ingredients)
            {
                IngredientInventoryService.Instance.ConsumeIngredient(ingredient);
            }
        }
        double price = PriceComputationService.Instance.ComputeOrderPrice(order);
        // TODO: PrintOrder(order, price, deliveryAddress);  (see sub-task PIZ-392)
    }
}
