using UnityEngine;

public enum PanState { Empty, Frying, Done, Burnt }

public class FryingPan : MonoBehaviour, IDropTarget
{
    public float cookTime = 7f;     // matang
    public float burnTime = 10f;    // lewat ini gosong
    public SpriteRenderer chickenVisual;     // child AyamDiWajan

    public PanState State { get; private set; } = PanState.Empty;
    float timer;

    static readonly Color Golden = new Color(1f, 0.78f, 0.3f);
    static readonly Color Burnt  = new Color(0.2f, 0.14f, 0.1f);

    void Start() { chickenVisual.gameObject.SetActive(false); }

    public bool CanAccept(Draggable item) =>
        State == PanState.Empty && item is IIngredient i && i.Ingredient == IngredientType.AyamMentah;

    public void Accept(Draggable item)
    {
        State = PanState.Frying;
        timer = 0f;
        chickenVisual.color = Color.white;
        chickenVisual.gameObject.SetActive(true);
    }

    void Update()
    {
        if (State == PanState.Empty || State == PanState.Burnt) return;
        if (!GameManager.Instance.IsPlaying) return;

        timer += Time.deltaTime;

        if (timer >= burnTime)      { State = PanState.Burnt; chickenVisual.color = Burnt; }
        else if (timer >= cookTime) { State = PanState.Done;  chickenVisual.color = Golden; }
        else                        { chickenVisual.color = Color.Lerp(Color.white, Golden, timer / cookTime); }
    }

    public IngredientType ResultIngredient =>
        State == PanState.Burnt ? IngredientType.AyamGosong : IngredientType.AyamMatang;

    public void Clear()
    {
        State = PanState.Empty;
        chickenVisual.gameObject.SetActive(false);
    }
}