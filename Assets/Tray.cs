using System.Collections.Generic;
using UnityEngine;

public class Tray : Draggable, IDropTarget
{
    [SerializeField] private IconRow icons;
    [SerializeField] private int maxItems = 6;

    readonly List<IngredientType> contents = new List<IngredientType>();
    public IReadOnlyList<IngredientType> Contents => contents;

    // terima bahan apa pun, tapi tiap jenis cuma satu
    public bool CanAccept(Draggable item) =>
        item is IIngredient i && contents.Count < maxItems && !contents.Contains(i.Ingredient);

    public void Accept(Draggable item)
    {
        contents.Add(((IIngredient)item).Ingredient);
        if (icons != null) icons.Show(contents);
    }

    public void Clear()
    {
        contents.Clear();
        if (icons != null) icons.Clear();
    }

    // nampan dijatuhkan ke pelanggan / tempat sampah -> isi habis, nampan balik ke meja
    protected override void Accepted()
    {
        Clear();
        SnapBack();
    }
}