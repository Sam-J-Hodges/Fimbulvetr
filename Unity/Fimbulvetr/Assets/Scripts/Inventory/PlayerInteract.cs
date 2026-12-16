using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PlayerInteract : MonoBehaviour
{
    [Header("PlayerControls")]
    [SerializeField] private MonoBehaviour playerMovement;
    [SerializeField] private MonoBehaviour cameraControl;

    [Header("Interaction Settings")]
    public float interactRange = 2f;
    public LayerMask interactLayer;

    [Header("UI Reference")]
    public TextMeshProUGUI promptText;
    public Transform backpackContainer;
    public GameObject itemButtonPrefab;
    [SerializeField] private int maxItems = 10;
    public Transform dropOptionsContainer;
    public Transform ConsumeOptionsContainer;

    [Header("Cooking")]
    public GameObject CookingMenu;
    public Transform cookingContainer;
    [SerializeField] private GameObject BackpackUI;

    private void Update()
    {
        CheckForInteractable();
    }

    public void CloseCookingMenu()
        {
            CookingMenu.SetActive(false);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            playerMovement.enabled = true;
            cameraControl.enabled = true;
        }

    private void CheckForInteractable()
    {
        promptText.text = "";
        
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange, interactLayer))
        {
            if (hit.collider.CompareTag("Fire") && Input.GetKeyDown(KeyCode.F))
            {
                if (!BackpackUI.activeSelf && !CookingMenu.activeSelf)
                {
                    CookingMenu.SetActive(true);
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    playerMovement.enabled = false;
                    cameraControl.enabled = false;
                }
            }
            
            InteractableItem item = hit.collider.GetComponent<InteractableItem>();

            if (item != null)
            {
                promptText.text = item.itemName;
                HandleInput(item);
            }
        }
    }

    private void ShowDropButton(InteractableItem item, GameObject backpackButton)
    {
        GameObject dropButton = Instantiate(itemButtonPrefab, dropOptionsContainer);
        
        TextMeshProUGUI buttonText = dropButton.GetComponentInChildren<TextMeshProUGUI>();
        
        if (buttonText != null)
        {
            buttonText.text = "Drop " + item.itemName;
        }
        
        GameObject consumeButton = Instantiate(itemButtonPrefab, ConsumeOptionsContainer);
        TextMeshProUGUI consumeText = consumeButton.GetComponentInChildren<TextMeshProUGUI>();

        if (consumeText != null)
        {
            consumeText.text = "Consume " + item.itemName;
        }

        Button dropBtn = dropButton.GetComponent<Button>();
        dropBtn.onClick.AddListener(() =>
        {
            GameObject collectedObject = item.gameObject;
            
            if (collectedObject != null && item.destroyOnCollect)
            {
                if (collectedObject.CompareTag("Food"))
                {
                    Vector3 playerPosition = transform.position + transform.forward * 1f;
                    collectedObject.transform.position = playerPosition;
                }
                
                collectedObject.SetActive(true);
            }

            RemoveItemUI(item, backpackButton, dropButton, consumeButton);
        });

        Button consumeBtn = consumeButton.GetComponent<Button>();
        consumeBtn.onClick.AddListener(() =>
        {
            Debug.Log("Ate food");

            RemoveItemUI(item, backpackButton, dropButton, consumeButton);
        });
    }

    private void RemoveItemUI(InteractableItem item, GameObject backpackButton, GameObject dropButton, GameObject consumeButton)
    {
        if (cookingButtons.TryGetValue(item, out GameObject cookButton))
        {
            if (cookButton != null)
            {
                Destroy(cookButton);
            }
            cookingButtons.Remove(item);
        }

        if (dropButton != null) Destroy(dropButton);
        if (consumeButton != null) Destroy(consumeButton);
        if (backpackButton != null) Destroy(backpackButton);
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
            if (backpackContainer.childCount >= maxItems)
            {
                Debug.Log("Backpack is full");
                return;
            }

            if (item.CompareTag("Water"))
            {
                foreach (InteractableItem heldItem in cookingButtons.Keys)
                {
                    if (heldItem != null && heldItem.CompareTag("Water"))
                    {
                        Debug.Log("Already carrying a water source");
                        return;
                    }
                }
            }

            CreateBackpackButton(item);
            CreateCookingButton(item);

            if (item.destroyOnCollect)
            {
                item.gameObject.SetActive(false);
                promptText.text = "";
            }
        }
    }

    private Dictionary<InteractableItem, GameObject> cookingButtons = new Dictionary<InteractableItem, GameObject>();
    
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
            ShowDropButton(item, newButton);
        });
    }
    
    private void CreateCookingButton(InteractableItem item)
    {
        GameObject newButton = Instantiate(itemButtonPrefab, cookingContainer);
        
        cookingButtons[item] = newButton;
        
        TextMeshProUGUI buttonText = newButton.GetComponentInChildren<TextMeshProUGUI>();
        
        if (buttonText != null)
        {
            buttonText.text = "Cook " + item.itemName;
        }

        Button btn = newButton.GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            Debug.Log("Button Pressed");
        });
    }
}
