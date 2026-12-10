using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light light;
    public float rotationSpeed;
    public GameObject NightFreezeZone;

    private void Update()
    {
        light.transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime);

        bool isNight = light.transform.forward.y > 0f;
        NightFreezeZone.SetActive(isNight);
    }
}
