using UnityEngine;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 2f;
    public LayerMask interactLayer;

    [Header("UI Reference")]
    public TextMeshProUGUI promptText;
    public TextMeshProUGUI backpackText;

    private void Update()
    {
        CheckForInteractable();
    }

    private void CheckForInteractable()
    {

        promptText.text = "";
        
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange, interactLayer))
        {
            InteractableItem item = hit.collider.GetComponent<InteractableItem>();

            if (item != null)
            {
                promptText.text = item.itemName;
                HandleInput(item);
            }
        }
    }

    private void HandleInput(InteractableItem item)
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (item.category == InteractableItem.ItemCategory.Food)
            {
                Debug.Log("Ate food!");
            }
            else if (item.category == InteractableItem.ItemCategory.Water)
            {
                Debug.Log("Drank water!");
            }

            if (item.destroyOnConsume)
            {
                Destroy(item.gameObject);
                promptText.text = "";
            }
        }

        else if (Input.GetKeyDown(KeyCode.E))
        {
            backpackText.text += item.itemName + "\n";

            if (item.destroyOnCollect)
            {
                Destroy(item.gameObject);
                promptText.text = "";
            }
        }
    }
}
