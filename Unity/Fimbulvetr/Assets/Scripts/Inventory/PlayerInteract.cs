using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 2f;
    public LayerMask interactLayer;

    [Header("UI Reference")]
    public TextMeshProUGUI promptText;
    public Transform backpackContainer;
    public GameObject itemButtonPrefab;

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
            CreateBackpackButton(item);

            if (item.destroyOnCollect)
            {
                item.gameObject.SetActive(false);
                promptText.text = "";
            }
        }
    }

    private void CreateBackpackButton(InteractableItem item)
    {
        GameObject newButton = Instantiate(itemButtonPrefab, backpackContainer);

        TextMeshProUGUI buttonText = newButton.GetComponentInChildren<TextMeshProUGUI>();
        if (buttonText != null)
        {
            buttonText.text = item.itemName;
        }

        GameObject collectedObject = item.gameObject;
        Button btn = newButton.GetComponent<Button>();
        
        btn.onClick.AddListener(() => 
        {
            if (collectedObject != null)
            {
                if (collectedObject.CompareTag("Food"))
                {
                    Vector3 playerPosition = transform.position + transform.forward * 1f;
                    collectedObject.transform.position = playerPosition;
                }
                collectedObject.SetActive(true);
            }
            Destroy(newButton);
        });
    }
}
