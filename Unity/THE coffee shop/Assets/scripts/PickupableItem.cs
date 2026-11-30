using UnityEngine;

public class PickupableItem : MonoBehaviour
{
    private Rigidbody rb;

    private void Start()
    {
        // Getting the component Rigidbody
        rb = GetComponent<Rigidbody>();

        // Making sure that Rigidbody and Gravity are configured correctly initially
        SetRigidbodyState(true);
        EnableGravity(true);
    }

    public void PickUp(Transform destination)
    {
        // Teleport the object to the specified coordinates (hand coordinates)
        transform.SetParent(destination);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        // Turn off Rigidbody and Gravity, since the item is now held by the player
        SetRigidbodyState(true);
        EnableGravity(false);
    }

    public void Throw()
    {
        // Detach the item from your hand and add forward force to it for the throwing effect
        transform.SetParent(null);

        // Turn on Rigidbody and Gravity again for a correct fall
        SetRigidbodyState(false);
        EnableGravity(true);

        // Adding forward force for a throwing effect
        rb.AddForce(transform.forward * 10f, ForceMode.Impulse);
    }

    private void SetRigidbodyState(bool state)
    {
        if (rb != null)
        {
            rb.isKinematic = state;
            rb.useGravity = !state; // Turn on Gravity if the item does not hold
            rb.collisionDetectionMode = state ? CollisionDetectionMode.Continuous : CollisionDetectionMode.Discrete;
        }
    }

    private void EnableGravity(bool state)
    {
        if (rb != null)
        {
            rb.useGravity = state;
        }
    }
}
