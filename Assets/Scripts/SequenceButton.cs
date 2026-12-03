using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.EventSystems;

public class SequenceButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    Texture2D[] textures;
    UnityEngine.UI.Image image;
    bool active = false;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void OnPointerDown(PointerEventData click) {
        if (active) 
        Destroy(gameObject);
    }

    public void setTexture(int texture)
    {
        image = GetComponent<UnityEngine.UI.Image>();
        image.sprite = Sprite.Create(textures[texture], new Rect(0, 0, textures[texture].width, textures[texture].height), new Vector2(.5f, .5f));
        transform.localScale = new UnityEngine.Vector3(.15f,.15f,.15f);
    }

    public void activate()
    {
        gameObject.GetComponent<UnityEngine.UI.Image>().color = new Color(255, 255, 255, 1);
        active = true;
    }
}
