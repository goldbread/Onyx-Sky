using System;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LightsOutButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    Texture2D[] textures = new Texture2D[2];
    UnityEngine.UI.Image image;
    Boolean on = true;
    int[] coords = new int[2];
    HudController controller;
    void Awake()
    {
        image = GetComponent<UnityEngine.UI.Image>();
        controller = transform.parent.transform.parent.GetComponent<HudController>();
    }

    public void OnPointerDown(PointerEventData click)
    {
        Flip();
        controller.Flip(coords[0], coords[1]);
        controller.Check();
    }

    public void Setup()
    {
        Flip();
        controller.Flip(coords[0], coords[1]);
    }

    public bool isOn()
    {
        return on;
    }

    public void Flip()
    {
        on = !on;
        image.sprite = Sprite.Create(textures[on ? 0 : 1], new Rect(0, 0, textures[on ? 0 : 1].width, textures[on ? 0 : 1].height), new Vector2(.5f, .5f));
        image.SetNativeSize();
    }

    public void setCoords(int x, int y)
    {
        coords[0] = x;
        coords[1] = y;
    }

    void Update()
    {
        
    }
}
