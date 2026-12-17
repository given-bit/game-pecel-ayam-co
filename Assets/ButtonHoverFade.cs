using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class ButtonHoverFade : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField, Range(0f, 1f)] private float hoverAlpha = 0.85f;   // kursor di atas tombol
    [SerializeField, Range(0f, 1f)] private float pressAlpha = 0.7f;    // saat ditekan
    [SerializeField] private float speed = 12f;

    CanvasGroup group;
    float target = 1f;
    bool hovering;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = 1f;
    }

    void OnEnable() { target = 1f; hovering = false; }

    void Update() =>
        group.alpha = Mathf.Lerp(group.alpha, target, speed * Time.unscaledDeltaTime);

    public void OnPointerEnter(PointerEventData e) { hovering = true;  target = hoverAlpha; }
    public void OnPointerExit(PointerEventData e)  { hovering = false; target = 1f; }
    public void OnPointerDown(PointerEventData e)  => target = pressAlpha;
    public void OnPointerUp(PointerEventData e)    => target = hovering ? hoverAlpha : 1f;
}