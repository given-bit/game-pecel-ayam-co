using UnityEngine;

public class TrashBin : MonoBehaviour, IDropTarget
{
    public bool CanAccept(Draggable item) => item is Tray t && t.Contents.Count > 0;
    public void Accept(Draggable item) { }   // Tray.Accepted() yang mengosongkan isinya
}