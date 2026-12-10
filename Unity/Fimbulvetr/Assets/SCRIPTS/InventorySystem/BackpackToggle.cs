using UnityEngine;

public class BackpackToggle : MonoBehaviour
{
    [SerializeField] private GameObject BackpackUI;
    [SerializeField] private MonoBehaviour playerMovement;
    [SerializeField] private MonoBehaviour cameraControl;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (BackpackUI.activeSelf == true)
            {
                BackpackUI.SetActive(false);

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                playerMovement.enabled = true;
                cameraControl.enabled = true;
            }
            else
            {
                BackpackUI.SetActive(true);

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                playerMovement.enabled = false;
                cameraControl.enabled = false;
            }
        }
    }
}
