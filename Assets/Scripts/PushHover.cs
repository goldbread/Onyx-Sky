using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PushHover : MonoBehaviour, IPointerDownHandler
{
    HudController hudcontroller;
    int[] cords = new int[2];
    void Start()
    {
        hudcontroller = transform.parent.transform.parent.GetComponent<HudController>();
    }

    public void OnPointerDown(PointerEventData click)
    {
        hudcontroller.push(cords[0] - 5,cords[1] - 2);
        Debug.Log("Clicked");
    }

    void Update()
    {
        transform.position = Mouse.current.position.ReadValue() / 48;
        cords[0] = (int)transform.position.x;
        cords[1] = (int)transform.position.y;
        transform.position = new Vector3(Mathf.FloorToInt(transform.position.x),Mathf.FloorToInt(transform.position.y),0) * 48;
        transform.position += new Vector3((5+1/12)*6,5.625f*6,0);
    }
}
