//核心玩法：
//类似小时候玩的那种拖动拼图，或者华容道，靠拖动交换位置，最终完成拼图
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class _MgrSlidePuzzle : MonoBehaviour
{
    public int gridSize = 3; // 拼图网格大小 (3x3)
    public Sprite puzzleImage; // 完整的拼图图片
    public Transform puzzleGrid; // 拼图网格父对象
    public GameObject piecePrefab; // 拼图碎片预制体

    private List<SlidePuzzlePiece> pieces = new List<SlidePuzzlePiece>();
    private Vector2Int emptyPosition; // 空白位置
    private bool isGameStarted = false;

    void Start()
    {
        GeneratePuzzle();
    }

    // 生成拼图
    public void GeneratePuzzle()
    {
        ClearPuzzle();
        CreatePieces();
        ShufflePieces();
        isGameStarted = true;
    }

    // 清除现有拼图
    void ClearPuzzle()
    {
        foreach (Transform child in puzzleGrid)
        {
            Destroy(child.gameObject);
        }
        pieces.Clear();
    }

    // 创建拼图碎片
    void CreatePieces()
    {
        // 计算每个碎片的尺寸
        float pieceWidth = 1.0f / gridSize;
        float pieceHeight = 1.0f / gridSize;

        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                // 最后一个碎片作为空白
                if (row == gridSize - 1 && col == gridSize - 1)
                {
                    emptyPosition = new Vector2Int(row, col);
                    continue;
                }

                // 创建碎片对象
                GameObject pieceObject = Instantiate(piecePrefab, puzzleGrid);
                pieceObject.transform.localScale = Vector3.one*pieceHeight;
                SlidePuzzlePiece piece = pieceObject.GetComponent<SlidePuzzlePiece>();
                
                // 设置碎片位置
                piece.SetPosition(new Vector2Int(row, col));
                piece.SetTargetPosition(new Vector2Int(row, col));
                
                // 设置碎片图片
                float u = col * pieceWidth;
                float v = (gridSize - 1 - row) * pieceHeight;
                piece.SetImage(puzzleImage, new Vector2(u, v), new Vector2(pieceWidth, pieceHeight));
                
                pieces.Add(piece);
            }
        }
    }

    // 打乱拼图
    void ShufflePieces()
    {
        // 进行1000次随机移动来打乱拼图
        for (int i = 0; i < 1000; i++)
        {
            List<Vector2Int> neighbors = GetNeighbors(emptyPosition);
            Vector2Int randomNeighbor = neighbors[Random.Range(0, neighbors.Count)];
            MovePiece(randomNeighbor, false);
        }
    }

    // 移动碎片
    public bool MovePiece(Vector2Int position, bool checkWin = true)
    {
        if (!IsAdjacent(position, emptyPosition))
            return false;

        // 找到要移动的碎片
        SlidePuzzlePiece pieceToMove = pieces.Find(p => p.GetCurrentPosition() == position);
        if (pieceToMove == null) return false;

        // 交换位置
        pieceToMove.SetPosition(emptyPosition);
        emptyPosition = position;

        // 检查是否获胜
        if (checkWin && CheckWin())
        {
            Debug.Log("恭喜完成拼图！");
        }

        return true;
    }

    // 检查是否相邻
    bool IsAdjacent(Vector2Int pos1, Vector2Int pos2)
    {
        int rowDiff = Mathf.Abs(pos1.x - pos2.x);
        int colDiff = Mathf.Abs(pos1.y - pos2.y);
        return (rowDiff == 1 && colDiff == 0) || (rowDiff == 0 && colDiff == 1);
    }

    // 获取相邻位置
    List<Vector2Int> GetNeighbors(Vector2Int position)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();
        
        if (position.x > 0) neighbors.Add(new Vector2Int(position.x - 1, position.y)); // 上
        if (position.x < gridSize - 1) neighbors.Add(new Vector2Int(position.x + 1, position.y)); // 下
        if (position.y > 0) neighbors.Add(new Vector2Int(position.x, position.y - 1)); // 左
        if (position.y < gridSize - 1) neighbors.Add(new Vector2Int(position.x, position.y + 1)); // 右
        
        return neighbors;
    }

    // 检查是否完成拼图
    bool CheckWin()
    {
        foreach (SlidePuzzlePiece piece in pieces)
        {
            if (!piece.IsAtTargetPosition())
                return false;
        }
        return true;
    }

    // 重置游戏
    public void ResetGame()
    {
        GeneratePuzzle();
    }
}
