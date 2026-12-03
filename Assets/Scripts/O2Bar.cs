using UnityEngine;

public class O2Bar : MonoBehaviour
{
    float level = -.21f;
    Material material;
    Renderer renderer;
    // Top of bar is -.21f
    // Bottom of bar is -.86f

    void Start()
    {
        renderer = GetComponent<Renderer>();
        material = renderer.material;
    }


    void Update()
    {
        material.SetFloat("_Level", level);
        level -= .0002f;
        if (transform.position.x > 9) {
            level = -.21f;
        }
    }
}
