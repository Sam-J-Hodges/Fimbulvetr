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
            GameObject hit = hitData.collider.gameObject;
            string tag = hit.name;
            Debug.Log(tag);
            

            if (tag == "weeping cube")
            {
                LookAtWeeping.Invoke();
            }
            else
            {
                LookNotAtWeeping.Invoke();
            }
        }
        else
        {
            Debug.Log("Not looking at anything");
            LookNotAtWeeping.Invoke();
        }

    }

}
