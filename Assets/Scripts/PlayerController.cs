using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public Vector2Int position = new Vector2Int(1,1); // Starting position
    public int[,] maze;
    public GameObject winPanel;
    
    private bool hasWon = false;
    
    [System.Obsolete]
    void Start()
    {
        // Get the maze from MazeManager
        maze = FindObjectOfType<MazeManager>().maze;
        transform.position = new Vector3(position.x, position.y, 0);
        winPanel.SetActive(false);
    }

    void Update()
    {
        if (hasWon) return;

        Vector2Int move = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.UpArrow)) move = Vector2Int.up;
        if (Input.GetKeyDown(KeyCode.DownArrow)) move = Vector2Int.down;
        if (Input.GetKeyDown(KeyCode.LeftArrow)) move = Vector2Int.left;
        if (Input.GetKeyDown(KeyCode.RightArrow)) move = Vector2Int.right;

        Vector2Int newPos = position + move;

        if (maze[newPos.y, newPos.x] != 1) // Check wall
        {
            position = newPos;
            transform.position = new Vector3(position.x, position.y, 0);

            if (maze[position.y, position.x] == 2)
            {
                ShowWinPopup();
            }
        }
    }

    void ShowWinPopup()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f;
        hasWon = true;
    }
}