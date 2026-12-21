class IngredientInventoryService
{
    private static IngredientInventoryService _instance;

    public static IngredientInventoryService Instance
    {
        get
        {
            if (_instance == null)
                _instance = new IngredientInventoryService();

            return _instance;
        }
    }

    private Dictionary<Ingredient, double> _ingredientInventory =
        new Dictionary<Ingredient, double>();

    public void RefillIngredient(Ingredient ingredient, double amount)
    {
        // TODO (see sub-task PIZ-391)
    }

    public void ConsumeIngredient(Ingredient ingredient)
    {
        double requiredAmount = 1;
        if (Pizza.IsDough(ingredient))
        {
            switch (ingredient)
            {
                case Ingredient.FamilyDough:
                    requiredAmount = 2.25;
                    ingredient = Ingredient.RegularDough;
                    break;
                case Ingredient.PartyDough:
                    requiredAmount = 1.67;
                    ingredient = Ingredient.RegularDough;
                    break;
            }
        }

        double inventoryLeft = _ingredientInventory[ingredient] - requiredAmount;
        if (inventoryLeft < 0)
            throw new InvalidOperationException("Not enough ingredient");

        lock (_ingredientInventory)
        {
            _ingredientInventory[ingredient] = inventoryLeft;
        }
    }
}
