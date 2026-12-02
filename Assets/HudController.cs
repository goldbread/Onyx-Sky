using System.ComponentModel.Design;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;

public class HudController : MonoBehaviour
{
    [SerializeField]
    GameObject LightsOutButton;
    [SerializeField]
    int LightsOutSize;
    GameObject[][] grid;
    void Start()
    {
        LightsOut();
    }

    void Update()
    {
        
    }

    void LightsOut()
    {
        grid = new GameObject[LightsOutSize][];
        for (int i = 0; i < LightsOutSize; i++){
            grid[i] = new GameObject[LightsOutSize];
        }

        for (int i = 0; i < LightsOutSize; i++)
        {
            for (int j = 0; j < LightsOutSize; j++)
            {
                GameObject temp = Instantiate(LightsOutButton, new UnityEngine.Vector3(i * 85 + 280,(j) * 85 + 150,0), UnityEngine.Quaternion.identity);
                temp.transform.SetParent(transform);
                temp.transform.localScale = new UnityEngine.Vector3(.25f,.25f,.25f);
                temp.SetActive(true);
                grid[i][j] = temp;
                temp.GetComponent<LightsOutButton>().setCoords(i,j);
            }
        }
        
        for (int i = 0; i < 3; i++)
        {
            grid[Random.Range(0,3)][Random.Range(0,3)].GetComponent<LightsOutButton>().Setup();
        }

    }

    public void Flip(int x, int y)
    {
        for (int i = -1; i < 2; i += 2)
        {
            if (x + i >= 0 && x + i < LightsOutSize)
            {
                grid[i+x][y].GetComponent<LightsOutButton>().Flip();
            }
            if (y + i >= 0 && y + i < LightsOutSize)
            {
                grid[x][y+i].GetComponent<LightsOutButton>().Flip();
            }
        }
    }

    public void Check()
    {
        for (int i = 0; i < LightsOutSize; i++)
        {
            for (int j = 0; j < LightsOutSize; j++)
            {
                if (!grid[i][j].GetComponent<LightsOutButton>().isOn())
                return;
            }
        }
        for (int i = 0; i < LightsOutSize; i++)
        {
            for (int j = 0; j < LightsOutSize; j++)
            {
                Destroy(grid[i][j]);
            }
            LightsOut();
        }
    }
}
