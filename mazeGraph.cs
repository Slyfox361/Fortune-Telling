using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class mazeGraph
{
    public class mazeCell
    {
        public int x;
        public int y;
        public bool goodExit;
        public bool badExit;
        public bool spawnPoint;
        public List<mazeCell> neighbours = new List<mazeCell>();
        public Dictionary<string, bool> walls = new Dictionary<string, bool>{ //Left, Right, Up, Down
            {"L", true},
            {"R", true},
            {"U", true},
            {"D", true}
        }; 
        public bool visited = false;

        public mazeCell(int ex, int why)
        {
            x = ex;
            y = why;
        }

        public void removeWall(string where)
        {
            string[] valid = {"L", "R", "U", "D"};
            if (valid.Contains(where))
            {
                walls[where] = false;
            }
            else
            {
                Debug.Log("bad input");
            }
        }
    }

    public int size;
    public mazeCell[,] graph;

    public mazeGraph(int s)
    {
        size = s;
        graph = new mazeCell[size,size];

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                graph[i,j] = new mazeCell(i,j);
            }
        }

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (i > 0) graph[i,j].neighbours.Add(graph[i-1,j]);
                if (i < size-1) graph[i,j].neighbours.Add(graph[i+1,j]);
                if (j < size-1) graph[i,j].neighbours.Add(graph[i,j+1]);
                if (j > 0) graph[i,j].neighbours.Add(graph[i,j-1]);
            }
        }
    }

    public void generateMaze()
    {
        Stack<mazeCell> cellStack = new Stack<mazeCell>();
        mazeCell currentCell;
        cellStack.Push(graph[Random.Range(0, size), Random.Range(0, size)]);

        while (cellStack.Count > 0)
        {
            currentCell = cellStack.Peek();
            currentCell.visited = true;

            List<int> univisitedNeighbours = new List<int>();

            for (int i = 0; i < currentCell.neighbours.Count; i++)
            {
                if (!currentCell.neighbours[i].visited) {univisitedNeighbours.Add(i);}  
            }

            if (univisitedNeighbours.Count == 0)
            {
                currentCell = cellStack.Pop();
            }
            else
            {
                int index = Random.Range(0,univisitedNeighbours.Count);
                mazeCell neighbour = currentCell.neighbours[univisitedNeighbours[index]];

                int[] ccPos = {currentCell.x, currentCell.y};
                int[] nPos = {neighbour.x, neighbour.y};

                string dir = getRelativePosition(ccPos, nPos);
                currentCell.removeWall(dir);
                dir = getOppositeDirection(dir);
                neighbour.removeWall(dir);
                neighbour.visited = true;
                cellStack.Push(neighbour);
            }
        } 

        bool same = true;
        int[] gc = new int[2] {0,0};
        int[] bc = new int[2] {0,0};
        int[] sp = new int[2] {0,0};

        while (same == true)
        {
            gc = new int[2] {Random.Range(0, size), Random.Range(0, size)};
            bc = new int[2] {Random.Range(0, size), Random.Range(0, size)};
            sp = new int[2] {Random.Range(0, size), Random.Range(0, size)};
            if (gc[0] != bc[0] && gc[1] != bc[1] && gc[0] != sp[0] && bc[0] != sp[0] && gc[1] != sp[1] && bc[1] != sp[1])
            {
                same = false;
            }
        }

        graph[gc[0],gc[1]].goodExit = true;
        Debug.Log("good exit: (" + gc[0].ToString() + "," + gc[1].ToString() + ") ");
        graph[bc[0],bc[1]].badExit = true;
        Debug.Log("bad exit: (" + bc[0].ToString() + "," + bc[1].ToString() + ") ");
        graph[sp[0],sp[1]].spawnPoint = true;
        Debug.Log("spawn: (" + sp[0].ToString() + "," + sp[1].ToString() + ") ");
    }

    string getRelativePosition(int[] ccPos, int[] nPos)
    {
        if (nPos[0] > ccPos[0])
        {
            return "R";
        }
        else if (nPos[0] < ccPos[0])
        {
            return "L";
        }
        else if (nPos[1] > ccPos[1])
        {
            return "U";
        }
        else if (nPos[1] < ccPos[1])
        {
            return "D";
        }
        else
        {
            return null;
        }
    }

/*
    string getDirection(int i)
    {
        switch (i)
        {
            default:
                return null;
            case 0:
                return "L";
            case 1:
                return "R";
            case 2:
                return "U";
            case 3:
                return "D";
        }
    }
*/

    string getOppositeDirection(string d)
    {
        switch (d)
        {
            default:
                return null;
            case "L":
                return "R";
            case "R":
                return "L";
            case "U":
                return "D";
            case "D":
                return "U";
        }
    }

    public void debugDisplayGraph()
    {
        string tempText;
        Debug.Log("Maze:");
        for (int i = 0; i < size; i++)
        { 
            tempText = "";
            for (int j = 0; j < size; j++)
            {
                tempText = tempText + "(" + graph[i,j].x.ToString() + "," + graph[i,j].y.ToString() + ") ";
                
            }
            Debug.Log(tempText);
        }

        /*
        Debug.Log("\nNeighbours:");
        for (int i = 0; i < size; i++)
        { 
            tempText = "";
            for (int j = 0; j < size; j++)
            {
                tempText = tempText + "[";
                foreach (mazeCell cell in graph[i,j].neighbours)
                {
                    tempText = tempText + "(" + cell.x.ToString() + "," + cell.y.ToString() + ") ";
                }
                tempText = tempText + "]";
            }
            Debug.Log(tempText);
        }
        */

        Debug.Log("\nWalls:");
        for (int i = 0; i < size; i++)
        { 
            tempText = "";
            for (int j = 0; j < size; j++)
            {
                tempText = tempText + "\n(" + graph[i,j].x.ToString() + "," + graph[i,j].y.ToString() + "): " +  "[";
                foreach (KeyValuePair<string, bool> wall in graph[i,j].walls)
                {
                    tempText = tempText + "\n-----(" + wall.Key + "," + wall.Value.ToString() + "), ";
                }
                tempText = tempText + "]";
            }
            Debug.Log(tempText);
        }
    }
}
