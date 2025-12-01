using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialWaterDropletEx : MonoBehaviour
{
    public float speed = 0.5f;
    Transform platform;

    void Start()
    {
        platform = GameObject.Find("Platform").transform;
    }
    void Update()
    {
        // Move the water droplet towards the negative Y axis by speed * Time.deltaTime
        //
        transform.localPosition += Vector3.down * speed * Time.deltaTime;
        //

        // If it hits the platform, destroy the water droplet.
        //
        if (transform.position.y < platform.position.y)
        {
            Destroy(gameObject);
        }
        //
    }
}
