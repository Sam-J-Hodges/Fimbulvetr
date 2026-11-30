using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public KeyCode pickupKey = KeyCode.T; // Key for picking up an item
    public KeyCode throwKey = KeyCode.E; // Key for throwing an item
    public GameObject hand; // An object representing the location where the player holds items
    public float reachDistance = 4f; // Interaction distance

    private PickupableItem currentItem; // Link to the current item being picked up

    void Update()
    {
        if (Input.GetKeyDown(pickupKey))
        {
            TryPickupItem();
        }

        if (Input.GetKeyDown(throwKey))
        {
            if (currentItem != null)
            {
                // If we have an item, throw it away
                currentItem.Throw();
                currentItem = null; // We will reset the link because the item is no longer in hand
            }
        }
    }

    void TryPickupItem()
    {
        // Check if the item is already holding
        if (currentItem != null)
        {
            Debug.Log("You already have the item in your hands.");
            return;
        }

        // Checking if there is a hand object
        if (hand == null)
        {
            Debug.LogError("Hand object is not assigned.");
            return;
        }

        // Create a beam forward from the player
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Checking if the beam hits something
        if (Physics.Raycast(ray, out hit, reachDistance))
        {
            // Checking if an object has a PickupableItem component
            var item = hit.collider.GetComponent<PickupableItem>();
            if (item != null)
            {
                // Calling the method for picking up an object
                item.PickUp(hand.transform);
                currentItem = item;
            }
        }
    }
}
