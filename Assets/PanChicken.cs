using UnityEngine;

public class PanChicken : Draggable, IIngredient
{
    public FryingPan pan;

    public IngredientType Ingredient => pan.ResultIngredient;

    // baru bisa diangkat kalau sudah matang atau gosong
    protected override bool CanDrag() =>
        base.CanDrag() && (pan.State == PanState.Done || pan.State == PanState.Burnt);

    protected override void Accepted() { pan.Clear(); SnapBack(); }
}