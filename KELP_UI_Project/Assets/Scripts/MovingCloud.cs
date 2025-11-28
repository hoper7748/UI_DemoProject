using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingCloud : MonoBehaviour
{
    public float StartX;
    public float EndX;

    public float curTimer;
    public float moveDelay;

    public float speed;

    // Update is called once per frame
    void Update()
    {
        curTimer += Time.deltaTime;

        if (curTimer >= moveDelay && EndX > transform.position.x)
        {
            curTimer = 0;
            transform.position += Vector3.right * speed;
        }
        else if (curTimer >= moveDelay && EndX <= transform.position.x)
        {
            curTimer = 0;
            transform.position = new Vector3(StartX, transform.position.y, transform.position.z);
        }

    }
}
