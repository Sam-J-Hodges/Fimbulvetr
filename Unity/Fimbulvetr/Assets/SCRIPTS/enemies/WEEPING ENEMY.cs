using UnityEngine;
using UnityEngine.Events;

public class WEEPINGENEMY : MonoBehaviour
{
    [SerializeField] UnityEvent LookAtWeeping;
    [SerializeField] UnityEvent LookNotAtWeeping;

    public Camera m_Camera;


    void awake()
    {
        m_Camera = Camera.main;
    }


    // Update is called once per frame
    void Update()
    {
        

        Vector3 mousePosition = Input.mousePosition;
        Ray ray = m_Camera.ScreenPointToRay(mousePosition);
        RaycastHit hitData;

        if (Physics.Raycast(ray, out hitData))
        {
            string tag = hitData.collider.tag;
            Debug.Log("Ray hit " + tag);

            if (tag == "cube")
            {
                LookAtWeeping.Invoke();
            }
            else
            {
                LookNotAtWeeping.Invoke();
            }
        }

    }

}
