using UnityEngine;

public class Combat : MonoBehaviour
{
    public Camera m_Camera;

    void awake()
    {
        m_Camera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            Ray ray = m_Camera.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log("Ray Hit Something");
            }
            else
            {
                Debug.Log("Ray Hit Nothing");
            }
        }
    }
}
