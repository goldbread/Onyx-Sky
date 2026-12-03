using System;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class HUDGlitch : MonoBehaviour
{
    Image image;
    [SerializeField]
    Texture2D[] textures = new Texture2D[4];
    [SerializeField]
    float wait;

    void Start()
    {
        StartCoroutine(Glitch());
        image = GetComponent<Image>();
    }

    IEnumerator Glitch()
    {
        while (true) {
            yield return new WaitForSeconds(wait);
            int rand = UnityEngine.Random.Range(0,3);
            image.sprite = Sprite.Create(textures[rand], new Rect(0, 0, textures[rand].width, textures[rand].height), new Vector2(.5f, .5f));
        }
    }
}
