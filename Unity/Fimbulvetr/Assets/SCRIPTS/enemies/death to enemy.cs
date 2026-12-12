using UnityEngine;
using UnityEngine.Events;

public class deathtoenemy : MonoBehaviour
{
    [SerializeField] UnityEvent TouchEnemy;

    void OnTriggerEnter(Collider cube)
    {
        TouchEnemy.Invoke();
    }
}
