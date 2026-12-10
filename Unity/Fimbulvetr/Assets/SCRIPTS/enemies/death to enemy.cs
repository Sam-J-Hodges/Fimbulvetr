using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

public class deathtoenemy : MonoBehaviour
{
    [SerializeField] UnityEvent TouchEnemy;

    void OnTriggerEnter(Collider cube)
    {
        TouchEnemy.Invoke();
    }
}
