using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PushHover : MonoBehaviour, IPointerDownHandler
{
    HudController hudcontroller;
    int[] cords = {-1, 0};
    void Start()
    {
        hudcontroller = transform.parent.transform.parent.GetComponent<HudController>();
    }

    public void OnPointerDown(PointerEventData click)
    {
        hudcontroller.push((int)(Mouse.current.position.ReadValue().x) / 48 - 5,(int)(Mouse.current.position.ReadValue().y) / 48 - 2);
    }

    void Update()
    {
        
        if (cords[0] == -1)
        {
            transform.position = Mouse.current.position.ReadValue() / 48;
            transform.position = new Vector3((int)(transform.position.x),(int)(transform.position.y),0) * 48;
            transform.position += new Vector3((5+1/12)*6,5.625f*6,0);
        }
        else
        {
            transform.position = new Vector3((cords[0] + 5) * 48 + (5+1/12)*6, (cords[1] + 2) * 48 + 5.625f*6, 0);
        }
    }

    public void setCords(int x, int y)
    {
        cords[0] = x;
        cords[1] = y;
        gameObject.GetComponent<Image>().color = new Color(255, 255, 255, 0.3f);
        transform.localScale = new UnityEngine.Vector3(.1f,.1f,.1f);
    }
}
