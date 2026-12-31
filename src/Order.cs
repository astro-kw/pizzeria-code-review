class Order
{
    private readonly IReadOnlyList<Pizza> _pizzas;

    public IReadOnlyList<Pizza> Pizzas
    {
        get { return _pizzas; }
    }

    public Order(List<Pizza> pizzas)
    {
        _pizzas = pizzas;
    }
}
