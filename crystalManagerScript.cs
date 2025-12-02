using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
public class crystalManagerScript : MonoBehaviour
{
    [SerializeField] private roundManager roundManager;
    [SerializeField] private mazeGraph maze;
    [SerializeField] private GameObject mazeCellPrefab;
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private Transform cameraPos;
    [SerializeField] private GameObject mazePlayerPrefab;
    [SerializeField] private psychicManagerScript psyManager;
    [SerializeField] private customerManagerScript custManager;
    [SerializeField] private string goodorbad;
    [SerializeField] private int correctCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    void OnEnable() //event disptachers
    {
        customerManagerScript.crystalReading += mazeStart;
        mazePlayerScript.mazeExit += mazeEnd;
    }

    void OnDisable()
    {
        customerManagerScript.crystalReading -= mazeStart;
        mazePlayerScript.mazeExit -= mazeEnd;
    }

    void mazeStart()
    {
        maze = new mazeGraph(10);
        maze.generateMaze();
        cameraPos.position = new Vector3(4.5f, 4.5f, -10);
        int randomnumber = Random.Range(0,2);
        if (randomnumber == 0)
        {
            goodorbad = "good";
        }
        else
        {
            goodorbad = "bad";
        }
        drawMaze();
    }

    void mazeEnd(string result)
    {
        string correct = "incorrect";
        if (result == goodorbad)
        {
            correctCount++;
            correct = "correct";
            if (correctCount >= 3)
            {
                correctCount = 0;
                psyManager.updateLives(1);
            }
        }
        else
        {
            psyManager.updateLives(-1);
        }

        bool posOrNeg = false;
        if (result == "good")
        {
            posOrNeg = true;
        }

        custManager.updateCustomerHappiness(correct, posOrNeg, true);
        psyManager.updateMoney(custManager.payThePsychic());

        deleteMaze();

        if (psyManager.getLives() <= 0)
        {
            roundManager.endRounds();
        }
        else
        {
            roundManager.startNewRound(); //continues to the next round
        }
    }

    void drawMaze()
    {
        for (int i = 0; i < maze.size; i++)
        {
            for (int j = 0; j < maze.size; j++)
            {
                GameObject summonedCell = Instantiate(mazeCellPrefab, new Vector3(maze.graph[i,j].x, maze.graph[i,j].y, 0), Quaternion.identity);
                if (maze.graph[i,j].goodExit)
                {
                    summonedCell.GetComponent<SpriteRenderer>().material.color = Color.green;
                    summonedCell.GetComponent<mazeCellData>().goodExit = true;
                    if (goodorbad == "good")
                    {
                        Instantiate(targetPrefab, new Vector3(maze.graph[i,j].x, maze.graph[i,j].y, 0), Quaternion.identity);
                    }
                }
                else if (maze.graph[i,j].badExit)
                {
                    summonedCell.GetComponent<SpriteRenderer>().material.color = Color.red;
                    summonedCell.GetComponent<mazeCellData>().badExit = true;
                    if (goodorbad == "bad")
                    {
                        Instantiate(targetPrefab, new Vector3(maze.graph[i,j].x, maze.graph[i,j].y, 0), Quaternion.identity);
                    }
                }
                else if (maze.graph[i,j].spawnPoint)
                {
                    summonedCell.GetComponent<SpriteRenderer>().material.color = Color.blue;
                    Instantiate(mazePlayerPrefab, new Vector3(maze.graph[i,j].x, maze.graph[i,j].y, 0), Quaternion.identity);
                }

                foreach (KeyValuePair<string, bool> wall in maze.graph[i,j].walls)
                {
                    if (!wall.Value)
                    {
                        Transform wallchild = summonedCell.transform.Find("wall_" + wall.Key);
                        if (wallchild != null)
                        {
                            wallchild.gameObject.SetActive(false);
                        }
                        else
                        {
                            print("(" + i.ToString() + "," + j.ToString() + ") error: no wall found: wall_" + wall.Key);
                        }
                    }
                }
            }
        }
    }

    void deleteMaze()
    {
        GameObject[] allcells = GameObject.FindGameObjectsWithTag("mazeCell"); //removing all the mazeCell game objects
        foreach (GameObject cell in allcells)
        {
            Destroy(cell);
        }

        GameObject[] player = GameObject.FindGameObjectsWithTag("mazePlayer");
        foreach (GameObject p in player)
        {
            Destroy(p);
        }
    }
}
