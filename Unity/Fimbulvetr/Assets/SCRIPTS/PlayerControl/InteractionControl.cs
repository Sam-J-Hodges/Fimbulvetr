using UnityEngine;

public class Combat : MonoBehaviour
{
    public Camera m_Camera;
    public Rigidbody rb;
    public PutToSleep PTS;
    public ENEMYBEHAVIOUR EnemyBehaviour;

    void awake()
    {
        m_Camera = Camera.main;
    }

    private void Update()
    {
        Vector3 mousePosition = Input.mousePosition;
        Ray ray = m_Camera.ScreenPointToRay(mousePosition);
        RaycastHit hitData;

        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(ray, 10) && (Physics.Raycast(ray, out hitData)))
            {
                GameObject hit = hitData.collider.gameObject;
                string name = hit.name;
                string tag = hitData.collider.tag;

                if (tag == "friendly food")
                {
                    Debug.Log("Ray Hit food");
                    PTS.nap();
                }
                else
                {
                    Debug.Log("Ray did not hit a cube");
                }

            }
            
        }

        if (Physics.Raycast(ray, 20) && (Physics.Raycast(ray, out hitData)) && Input.GetKeyDown(KeyCode.E))
        {
            GameObject hit = hitData.collider.gameObject;
            string name = hit.name;
            string tag = hitData.collider.tag;
            
            if (tag == "cube")
            {
                EnemyBehaviour.ActivateTest();
            }
            
        }
    }
}
