using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlidePuzzlePiece : MonoBehaviour
{
    private Vector2Int currentPosition;
    private Vector2Int targetPosition;
    private Image pieceImage;
    [SerializeField]private SlidePuzzleManager slidePuzzleManager;

    void Start()
    {
        pieceImage = GetComponent<Image>();
        // puzzleManager = FindObjectOfType<PuzzleManager>();
        Debug.Log("asdfds");
    }

    // 设置当前位置
    public void SetPosition(Vector2Int position)
    {
        currentPosition = position;
        // 更新UI位置
        RectTransform rect = GetComponent<RectTransform>();
        float gridSize = slidePuzzleManager.gridSize;
        float cellSize = rect.parent.GetComponent<RectTransform>().rect.width / gridSize;
        rect.anchoredPosition = new Vector2(
            position.y * cellSize - (gridSize - 1) * cellSize / 2,
            (gridSize - 1 - position.x) * cellSize - (gridSize - 1) * cellSize / 2
        );
    }

    // 设置目标位置
    public void SetTargetPosition(Vector2Int position)
    {
        targetPosition = position;
    }

    // 获取当前位置
    public Vector2Int GetCurrentPosition()
    {
        return currentPosition;
    }

    // 检查是否在正确位置
    public bool IsAtTargetPosition()
    {
        return currentPosition == targetPosition;
    }

    // 设置图片
    public void SetImage(Sprite sprite, Vector2 uv, Vector2 size)
    {
        // 创建新的精灵，只显示图片的一部分
        Rect spriteRect = new Rect(
            uv.x * sprite.texture.width,
            uv.y * sprite.texture.height,
            size.x * sprite.texture.width,
            size.y * sprite.texture.height
        );
        
        Sprite newSprite = Sprite.Create(
            sprite.texture,
            spriteRect,
            new Vector2(0.5f, 0.5f)
        );

        if (pieceImage == null)
        {
            pieceImage = GetComponent<Image>();
        }
        pieceImage.sprite = newSprite;
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    // 点击事件
    public void OnClick()
    {
        slidePuzzleManager.MovePiece(currentPosition);
    }
}