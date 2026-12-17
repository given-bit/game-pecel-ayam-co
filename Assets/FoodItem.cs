using UnityEngine;

public class FoodItem : Draggable, IIngredient
{
    IngredientType type;
    public IngredientType Ingredient => type;

    public void Init(IngredientType t, Sprite s)
    {
        type = t;
        GetComponent<SpriteRenderer>().sprite = s;
    }

    // dijatuhkan di nampan/wajan -> makanannya diserahkan, salinan hilang
    protected override void Accepted() => Destroy(gameObject);

    // dilepas di tempat lain -> dibuang
    protected override void Rejected() => Destroy(gameObject);
}