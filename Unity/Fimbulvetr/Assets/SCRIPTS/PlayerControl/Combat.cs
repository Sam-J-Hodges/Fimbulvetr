using UnityEngine;

public class Combat : MonoBehaviour
{
    public Camera m_Camera;
    public Rigidbody rb;
    public KNOCKBACKABLEENEMY KBE;

    void awake()
    {
        m_Camera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            Ray ray = m_Camera.ScreenPointToRay(mousePosition);
            RaycastHit hitData;

            

            if (Physics.Raycast(ray, 10) && (Physics.Raycast(ray, out hitData)))
            {
                string tag = hitData.collider.tag;

                if (tag == "cube")
                {
                    Debug.Log("Ray Hit Something");
                    KBE.KnockBack(-100);
                }
                else
                {
                    Debug.Log("Ray did not hit a cube");
                }
            }
            
        }
    }
}
