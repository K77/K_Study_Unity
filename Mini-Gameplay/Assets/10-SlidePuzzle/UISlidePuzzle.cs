using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UISlidePuzzle : MonoBehaviour
{
    public SlidePuzzleManager slidePuzzleManager;
    public Button resetButton;
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public Text messageText;

    void Start()
    {
        resetButton.onClick.AddListener(ResetGame);
        easyButton.onClick.AddListener(() => SetDifficulty(3));
        mediumButton.onClick.AddListener(() => SetDifficulty(4));
        hardButton.onClick.AddListener(() => SetDifficulty(5));
    }

    // 重置游戏
    void ResetGame()
    {
        slidePuzzleManager.ResetGame();
        messageText.text = "游戏已重置！";
    }

    // 设置难度
    void SetDifficulty(int size)
    {
        slidePuzzleManager.gridSize = size;
        slidePuzzleManager.GeneratePuzzle();
        messageText.text = $"难度已设置为 {size}x{size}";
    }
}