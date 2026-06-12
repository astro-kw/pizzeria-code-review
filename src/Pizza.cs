class Pizza
{
    public List<Ingredient> Ingredients;

    public void addIngredient(Ingredient ingredient)
    {
        if (Ingredients.Contains(ingredient))
            throw new ArgumentException("Pizza already contains the ingredient!");

        if ((Ingredients.Count == 0 && !IsDough(ingredient))
            || (Ingredients.Count > 0 && IsDough(ingredient)))
            throw new ArgumentException("Dough must be the first ingredient.");

        Ingredients.Add(ingredient);
    }

    public static bool IsDough(Ingredient ingredient)
    {
        return ingredient.ToString().EndsWith("Dough");
    }
}
