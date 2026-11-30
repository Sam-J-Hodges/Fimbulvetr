using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class camera : MonoBehaviour
{

    

    Vector3 inputdir = new Vector3(0, 0, 0);


    private void Update()
    {
        
        if (Input.GetKey(KeyCode.A)) {
            inputdir.x = -10f;
            Debug.Log("Left");
        }
        
        else if (Input.GetKey(KeyCode.D)) {
            inputdir.x = +10f;
            Debug.Log("Right");
        }

        else {
            inputdir = new Vector3(0, 0, 0);
        }

        Vector3 moveDir = transform.right * inputdir.x;

        float moveSpeed = 1f;
        transform.position += moveDir * moveSpeed * Time.deltaTime;


    }
}
