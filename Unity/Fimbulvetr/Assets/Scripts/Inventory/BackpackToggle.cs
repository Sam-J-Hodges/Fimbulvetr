using UnityEngine;

public class BackpackToggle : MonoBehaviour
{
    [SerializeField] private GameObject BackpackUI;
    [SerializeField] private GameObject CookingMenu;
    [SerializeField] private MonoBehaviour playerMovement;
    [SerializeField] private MonoBehaviour cameraControl;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (!BackpackUI.activeSelf && CookingMenu.activeSelf)
            return;

            bool isOpening = !BackpackUI.activeSelf;
            BackpackUI.SetActive(isOpening);
            
            Cursor.lockState = isOpening ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isOpening;
            playerMovement.enabled = !isOpening;
            cameraControl.enabled = !isOpening;
        }
    }
}
