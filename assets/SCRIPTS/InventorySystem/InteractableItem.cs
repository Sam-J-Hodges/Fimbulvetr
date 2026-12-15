using UnityEngine;

public class InteractableItem : MonoBehaviour
{
    public enum ItemCategory { Food, Water }

    [Header("Item Settings")]
    public string itemName = "New Item";
    public ItemCategory category;
    public bool destroyOnConsume = true;
    public bool destroyOnCollect = true;
}
