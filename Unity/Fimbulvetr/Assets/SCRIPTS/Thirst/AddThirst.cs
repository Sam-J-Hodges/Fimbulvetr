using UnityEngine;

public class AddThirst : MonoBehaviour
{
    public Thirst thirstScript;
    public float refillAmount = 1f;
    public float interactRange = 2f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

            if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
            {
                if (hit.collider.CompareTag("Water"))
                {
                    thirstScript.AddThirst(refillAmount);
                }
            }
        }
    }
}
