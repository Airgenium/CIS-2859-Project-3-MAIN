using UnityEngine;

public class MazeManager : MonoBehaviour
{
    public GameObject wallPrefab;
    public GameObject pathPrefab;
    public GameObject goalPrefab;

    public int[,] maze = new int[,]
    {
        {1,1,1,1,1,1,1},
        {1,0,1,0,1,0,1},
        {1,0,0,0,0,0,1},
        {1,1,1,1,0,1,1},
        {1,0,0,1,0,1,1},
        {1,1,0,0,0,0,1},
        {1,1,1,1,0,1,1},
        {1,0,0,0,0,0,1},
        {1,0,1,1,1,0,1},
        {1,0,0,0,1,0,1},
        {1,0,1,2,1,0,1},
        {1,1,1,1,1,1,1}
    };

    void Start()
    {
        for(int y=0; y<maze.GetLength(0); y++)
        {
            for(int x=0; x<maze.GetLength(1); x++)
            {
                GameObject toInstantiate = null;
                if(maze[y,x] == 1) toInstantiate = wallPrefab;
                else if(maze[y,x] == 0) toInstantiate = pathPrefab;
                else if(maze[y,x] == 2) toInstantiate = goalPrefab;

                if(toInstantiate != null)
                {
                    Instantiate(toInstantiate, new Vector3(x, y, 0), Quaternion.identity);
                }
            }
        }
    }
}
