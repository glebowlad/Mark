using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public float Speed = 30f;
    public float ScreenBorder = 5f;
    public float SmoothTime = 0.5f;
    private Vector3 targetPos;
    private Vector3 velocity = Vector3.zero;


    public void Start()
    {
        targetPos = transform.position;
    }
    void Update()
    {
        if (Input.GetKey(KeyCode.W) || Input.mousePosition.y >= Screen.height - ScreenBorder)
        {
            transform.Translate(Vector3.back * Speed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.S) || Input.mousePosition.y <= ScreenBorder)
        {
            transform.Translate(Vector3.forward * Speed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.D) || Input.mousePosition.x >= Screen.width - ScreenBorder)
        {
            transform.Translate(Vector3.left * Speed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.A) || Input.mousePosition.x <= ScreenBorder)
        {
            transform.Translate(Vector3.right * Speed * Time.deltaTime, Space.World);
        }
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, SmoothTime);
    }
}
