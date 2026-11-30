using UnityEngine;
using UnityEngine.Events;

public class CustomerOrder : MonoBehaviour
{
    public string[] drinks = {"coffee", "cappucino", "Americano",};
    public string[] syrups = {"vanilla", "caramel", "hazelnut"};
    private string[] syrupCase = {"true", "false"};
    
    [SerializeField] private int runOrder;
    [SerializeField] private int syrupOrder;
    [SerializeField] private int syrupChoice;
    private bool OrderComplete = false;
    private int CustomerCount = 1;
    void Start()
    {
        Debug.Log("press space to call customer" + CustomerCount);
    }

    Vector3 inputdir = new Vector3(0, 0, 0);
    // Time time = new Time(5f);

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            inputdir.z = -10f;
            runOrder = Random.Range(0, drinks.Length);
            syrupOrder = Random.Range(0, syrupCase.Length);
            syrupChoice = Random.Range(0, syrups.Length);
            if (syrupOrder == 2)
            {
                Debug.Log("Hi can I have a " + drinks [runOrder] + " with " + Random.Range(0,3) +  " pumps of " + syrups [syrupChoice] + " please.");
            }
            else
            {
                Debug.Log("Hi can I have a " + drinks [runOrder] + " please");
            }
        }
        
        else 
        {
            inputdir = new Vector3(0, 0, 0);
        }

        if (OrderComplete == true)
        {
            Debug.Log("Thank you, press space to call the next customer");
            OrderComplete = false;
        }

        Vector3 moveDir = transform.forward * inputdir.z;

        float moveSpeed = 50f;
        transform.position += moveDir * moveSpeed * Time.deltaTime;


    }
    
}
