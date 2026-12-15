using UnityEngine;

public class AddHunger : MonoBehaviour
{
    public Hunger hungerScript;
    public float refillAmount = 0.25f;
    public float interactRange = 5f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

            if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
            {
                if (hit.collider.CompareTag("Food"))
                {
                    hungerScript.AddHunger(refillAmount);
                    Destroy(hit.collider.gameObject);
                }
            }
        }
    }
}
