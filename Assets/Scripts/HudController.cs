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
    [SerializeField]
    GameObject tiles;
    [SerializeField]
    GameObject underlines;
    [SerializeField]
    GameObject stackpushed;
    [SerializeField]
    GameObject box;
    [SerializeField]
    GameObject pusher;
    [SerializeField]
    GameObject hover;
    GameObject[][] grid;
    int[,] items;
    GameObject[] itemObjects = new GameObject[4];
    int selected = -1;
    void Start()
    {
        StackPusher();
        //LightsOut();
    }

    void Update()
    {
        //Debug.Log(selected);
    }

    void StackPusher() {
        items = new int[4,2];
        box.SetActive(true);
        pusher.SetActive(true);
        GameObject border = Instantiate(tiles, new UnityEngine.Vector3(0,0,0), UnityEngine.Quaternion.identity);
        border.SetActive(true);
        border.transform.SetParent(underlines.transform);
        border.transform.localScale = new UnityEngine.Vector3(.6f,.6f,.6f);
        border.transform.position = new UnityEngine.Vector3(transform.position.x-72,transform.position.y,0);

        pusher.transform.SetParent(underlines.transform);
        pusher.transform.localScale = new UnityEngine.Vector3(.06f,.06f,.06f);
        items[0,0] = Random.Range(0,6);
        items[0,1] = Random.Range(0,6);
        pusher.transform.position = new UnityEngine.Vector3(transform.position.x + -12f*6 + (items[0,0] - 3) * 48,transform.position.y + 6*.27f + (items[0,1] - 3) * 48,0);
        itemObjects[0] = pusher;

        for (int i = 0; i < 3; i++)
        {
            GameObject obj = Instantiate(stackpushed);
            obj.GetComponent<StackPushed>().init();
            obj.transform.SetParent(underlines.transform);
            obj.transform.localScale = new UnityEngine.Vector3(.1f,.1f,.1f);
            items[i+1,0] = Random.Range(0,6);
            items[i+1,1] = Random.Range(0,6);
            obj.GetComponent<StackPushed>().move(items[i+1,0],items[i+1,1]);
            itemObjects[i+1] = obj;
        }
    }
    
    public bool push(int x, int y)
    {
        if (selected == -1)
        {
            for (int i = 0; i < 4; i++)
            {
                if (items[i,0] == x && items[i,1] == y)
                {
                    selected = i;
                }
                Debug.Log(items[i,0] + ", " + items[i,1]);
            }
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                if (items[i,0] == x && items[i,1] == y)
                {
                    itemObjects[i+1].GetComponent<StackPushed>().move(x,y);
                }
                selected = -1;
            }
        }
        
        return false;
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
                temp.transform.SetParent(underlines.transform);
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
