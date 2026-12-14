using UnityEngine;
using System.Collections;
using System.Collections.Generic; 
using UnityEngine.Events;

public class KNOCKBACKABLEENEMY : MonoBehaviour
{
    public Combat Combat;
    public Rigidbody rb;

    [SerializeField] private UnityEvent SetNavMeshTrue;
    [SerializeField] private UnityEvent SetNavMeshFalse;
    [SerializeField] public int KBforce = 0;

    public void KnockBack(int KBforce)
    {
        SetNavMeshFalse.Invoke();
        rb.AddForce(transform.forward * KBforce);
        timer();
        rb.AddForce(-transform.forward * KBforce);
        SetNavMeshTrue.Invoke();
    }

    private IEnumerator timer()
    {
        yield return new WaitForSeconds(0.02f);
    }
}
