using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class HudController : MonoBehaviour
{
    [SerializeField]
    GameObject LightsOutButton;
    [SerializeField]
    int LightsOutSize;
    [SerializeField]
    GameObject border;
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
    [SerializeField]
    GameObject SequenceButton;
    GameObject[][] grid;
    int[,] items;
    GameObject[] itemObjects = new GameObject[4];
    GameObject selection;
    int selected = -1;
    GameObject[] buttons;
    void Start()
    {
        StartGame();
    }

    void StartGame() {
        Sequencer();
        /*
        switch (UnityEngine.Random.Range(0,2))
        {
            case 0:
                StackPusher();
                break;
            case 1:
                LightsOut();
                break;
        }
        */
    }

    void Update()
    {
        
    }

    void Sequencer()
    {
        buttons = new GameObject[6];
        for (int i = 0; i < 6; i++)
        {
            buttons[i] = Instantiate(SequenceButton);
            buttons[i].SetActive(true);
            buttons[i].transform.SetParent(underlines.transform);
            buttons[i].GetComponent<SequenceButton>().setTexture(i);
            spacing:
            buttons[i].transform.position = transform.position;
            buttons[i].transform.position += new UnityEngine.Vector3(UnityEngine.Random.Range(-30 * 8,16 * 8), UnityEngine.Random.Range(-24 * 6,24 * 6), 0);
            for (int j = 0; j < i; j++)
            {
                if (Vector3.Distance(buttons[i].transform.position, buttons[j].transform.position) < 80) {
                goto spacing;
                }
            }
        }
        StartCoroutine(SequenceLoop());
    }
    
    IEnumerator SequenceLoop()
    {
        for (int i = 0; i < 6; i++) {
            randomizer:
            int rand = UnityEngine.Random.Range(0,6);
            if (buttons[rand] == null)
            goto randomizer;
            buttons[rand].GetComponent<SequenceButton>().activate();
            yield return new WaitUntil(() => buttons[rand] == null);
        }
        StartGame();
    }

    void StackPusher() {
        hover.SetActive(true);
        items = new int[4,2];
        box.SetActive(true);
        pusher.SetActive(true);
        border.SetActive(true);
        border.SetActive(true);
        border.transform.SetParent(underlines.transform);
        border.transform.localScale = new UnityEngine.Vector3(.6f,.6f,.6f);
        border.transform.position = new UnityEngine.Vector3(transform.position.x-72,transform.position.y,0);

        pusher.transform.SetParent(underlines.transform);
        pusher.transform.localScale = new UnityEngine.Vector3(.06f,.06f,.06f);
        while (true) {
            items[0,0] = UnityEngine.Random.Range(0,7);
            items[0,1] = UnityEngine.Random.Range(0,7);
            if (!(items[0,0] == 3 && items[0,1] == 3))
            {
                break;
            }
        }
        pusher.transform.position = new UnityEngine.Vector3(transform.position.x + -12f*6 + (items[0,0] - 3) * 48,transform.position.y + 6*.27f + (items[0,1] - 3) * 48,0);
        itemObjects[0] = pusher;

        for (int i = 0; i < 3; i++)
        {
            GameObject obj = Instantiate(stackpushed);
            obj.GetComponent<StackPushed>().init();
            obj.transform.SetParent(underlines.transform);
            obj.transform.localScale = new UnityEngine.Vector3(.1f,.1f,.1f);
            inner:
            items[i+1,0] = UnityEngine.Random.Range(0,7);
            items[i+1,1] = UnityEngine.Random.Range(0,7);
            for (int j = 0; j < i + 1; j++)
            {
                if (items[j,0] == items[i+1,0] && items[j,1] == items[i+1,1] || items[i+1,0] == 3 && items[i+1,1] == 3)
                goto inner;
            }
            obj.GetComponent<StackPushed>().move(items[i+1,0],items[i+1,1]);
            itemObjects[i+1] = obj;
        }
    }
    
    public bool push(int x, int y)
    {
        if (x < 0 || x > 6 || y < 0 || y > 6)
        {
            selected = -1;
            Destroy(selection);
            return false;
        }
        if (selected == -1)
        {
            for (int i = 0; i < 4; i++)
            {
                if (items[i,0] == x && items[i,1] == y && Math.Abs(items[i,0] - items[0,0]) <= 1 && Math.Abs(items[i,1] - items[0,1]) <= 1)
                {
                    selected = i;
                    selection = Instantiate(hover);
                    selection.transform.SetParent(underlines.transform);
                    selection.GetComponent<PushHover>().setCords(x,y);
                }
            }
        }
        else
        {
            if (items[selected,0] == -1)
            {
                return false;
            }
            for (int i = 0; i < 4; i++)
            {
                if (items[i,0] == x && items[i,1] == y)
                {
                    selected = -1;
                    Destroy(selection);
                    return false;
                }
            }
            if (selected == 0 && (x != 3 || y != 3))
            {
                items[selected,0] = x;
                items[selected,1] = y;
                pusher.transform.position = new UnityEngine.Vector3(transform.position.x + -12f*6 + (items[0,0] - 3) * 48,transform.position.y + 6*.27f + (items[0,1] - 3) * 48,0);
            }
            else
            {
                if (!(Math.Abs(items[selected,0] - items[0,0]) <= 1 && Math.Abs(items[selected,1] - items[0,1]) <= 1 && Math.Abs(items[0,0] - x) <= 1 && Math.Abs(items[0,1] - y) <= 1))
                {
                    selected = -1;
                    Destroy(selection);
                    return false;
                }
                items[selected,0] = x;
                items[selected,1] = y;
                itemObjects[selected].GetComponent<StackPushed>().move(x,y);
                if (x == 3 && y == 3)
                {
                    items[selected,0] = -1;
                    Destroy(itemObjects[selected]);
                    for (int i = 1; i < 4; i++)
                    {
                        if (items[i,0] != -1)
                        {
                            break;
                        }
                        if (i == 3)
                        {
                            hover.SetActive(false);
                            border.SetActive(false);
                            pusher.SetActive(false);
                            box.SetActive(false);
                            Destroy(selection);
                            StartGame();
                        }
                    }
                }
            }
            selected = -1;
            Destroy(selection);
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
            grid[UnityEngine.Random.Range(0,4)][UnityEngine.Random.Range(0,4)].GetComponent<LightsOutButton>().Setup();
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
        }
        StartGame();
    }
}
