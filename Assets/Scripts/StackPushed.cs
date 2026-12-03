using UnityEngine;
using UnityEngine.Animations;

public class StackPushed : MonoBehaviour
{
    [SerializeField]
    Texture2D[] textures;

    public void init()
    {
        gameObject.SetActive(true);
        int rand = Random.Range(0,5);
        gameObject.GetComponent<UnityEngine.UI.Image>().sprite = Sprite.Create(textures[rand], new Rect(0, 0, textures[rand].width, textures[rand].height), new Vector2(.5f, .5f));
    }

    public void move(int x, int y)
    {
        transform.position = new UnityEngine.Vector3(transform.parent.transform.parent.transform.position.x + -12.33f*6 + (x - 3) * 48,transform.parent.transform.parent.transform.position.y + 6*.3f + (y - 3) * 48,0);
    }
}
