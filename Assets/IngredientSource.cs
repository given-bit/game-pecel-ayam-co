using UnityEngine;

public class IngredientSource : Draggable, IIngredient
{
    public IngredientType type;
    public int unlockDay = 1;        // nasi/ayam/sambel 1, tahu/tempe 2, lalapan 3, es teh 5

    public IngredientType Ingredient => type;

    protected override void Awake()
    {
        base.Awake();
        if (GameManager.CurrentDay < unlockDay) gameObject.SetActive(false);
    }
}