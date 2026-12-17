using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum IngredientType { Nasi, AyamMentah, AyamMatang, AyamGosong, Sambel, Lalapan, TahuTempe, SateUsus }
public enum OrderResult { Satisfied, Timeout, WrongOrder }
public enum CustomerState { Entering, Waiting, Leaving }

public interface IIngredient { IngredientType Ingredient { get; } }

public interface IDropTarget
{
    bool CanAccept(Draggable item);
    void Accept(Draggable item);
}

public class Order
{
    public readonly List<IngredientType> Items = new List<IngredientType>();

    // urutan tidak penting, isi harus sama persis
    public bool Matches(IReadOnlyList<IngredientType> given)
    {
        return Items.Count == given.Count &&
               Items.OrderBy(x => x).SequenceEqual(given.OrderBy(x => x));
    }
}

public static class OrderFactory
{
    public static Order Create(DayConfig cfg)
    {
        var o = new Order();
        o.Items.AddRange(cfg.baseItems);
        foreach (var opt in cfg.optionalItems)
            if (Random.value < 0.5f) o.Items.Add(opt);   // tahu/tempe opsional
        return o;
    }
}