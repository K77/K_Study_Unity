// using System;
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;
// using UnityEngine.EventSystems;
//
// /// <summary>
// /// 拼图碎片脚本
// /// </summary>
// public class PuzzlePiece : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler
// {
//     [HideInInspector] public Vector2 correctPosition; // 正确位置
//     [HideInInspector] public int index; // 碎片索引
//     private RectTransform rectTransform;
//     private CanvasGroup canvasGroup;
//     private bool isInCorrectPosition = false;
//     private Vector2 startPos;
//     private PuzzleManager puzzleManager;
//
//     void Start()
//     {
//         rectTransform = GetComponent<RectTransform>();
//         canvasGroup = GetComponent<CanvasGroup>();
//         puzzleManager = FindObjectOfType<PuzzleManager>();
//     }
//
//     /// <summary>
//     /// 初始化碎片
//     /// </summary>
//     /// <param name="pos">正确位置</param>
//     /// <param name="idx">索引</param>
//     /// <param name="manager">管理器引用</param>
//     public void Initialize(Vector2 pos, int idx, PuzzleManager manager)
//     {
//         correctPosition = pos;
//         index = idx;
//         puzzleManager = manager;
//         startPos = rectTransform.anchoredPosition;
//     }
//
//     /// <summary>
//     /// 开始拖拽
//     /// </summary>
//     public void OnBeginDrag(PointerEventData eventData)
//     {
//         if (isInCorrectPosition) return;
//         canvasGroup.alpha = 0.6f;
//         canvasGroup.blocksRaycasts = false;
//         transform.SetAsLastSibling();
//     }
//
//     /// <summary>
//     /// 拖拽过程中
//     /// </summary>
//     public void OnDrag(PointerEventData eventData)
//     {
//         if (isInCorrectPosition) return;
//         RectTransform parentRect = transform.parent as RectTransform;
//         RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
//         rectTransform.anchoredPosition = localPoint;
//     }
//
//     /// <summary>
//     /// 结束拖拽
//     /// </summary>
//     public void OnEndDrag(PointerEventData eventData)
//     {
//         canvasGroup.alpha = 1f;
//         canvasGroup.blocksRaycasts = true;
//         if (isInCorrectPosition) return;
//         puzzleManager.CheckSnap(this);
//     }
//
//     /// <summary>
//     /// 吸附到正确位置
//     /// </summary>
//     public void SnapToCorrectPosition()
//     {
//         StartCoroutine(SnapCoroutine(correctPosition));
//         isInCorrectPosition = true;
//         canvasGroup.blocksRaycasts = false;
//     }
//
//     /// <summary>
//     /// 吸附动画协程
//     /// </summary>
//     private IEnumerator SnapCoroutine(Vector2 targetPos)
//     {
//         float duration = 0.3f;
//         float elapsed = 0f;
//         Vector2 startPos = rectTransform.anchoredPosition;
//         while (elapsed < duration)
//         {
//             elapsed += Time.deltaTime;
//             float t = elapsed / duration;
//             rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
//             yield return null;
//         }
//         rectTransform.anchoredPosition = targetPos;
//         puzzleManager.CheckPuzzleComplete();
//     }
//
//     /// <summary>
//     /// 重置碎片位置
//     /// </summary>
//     public void ResetPiece()
//     {
//         rectTransform.anchoredPosition = startPos;
//         isInCorrectPosition = false;
//         canvasGroup.blocksRaycasts = true;
//     }
// }
//
// /// <summary>
// /// 拼图游戏管理器
// /// </summary>
// public class PuzzleManager : MonoBehaviour
// {
//     [Header("拼图设置")]
//     public Texture2D puzzleImage; // 拼图原图
//     public int gridRows = 3; // 网格行数
//     public int gridColumns = 3; // 网格列数
//     public float snapThreshold = 50f; // 吸附阈值
//
//     [Header("UI元素")]
//     public GameObject puzzlePiecePrefab; // 拼图碎片预制体
//     public Transform puzzleContainer; // 拼图容器
//     public GameObject winPanel; // 胜利面板
//     public Text winText; // 胜利文本
//     public Button resetButton; // 重置按钮
//
//     private List<PuzzlePiece> pieces = new List<PuzzlePiece>();
//     private List<Vector2> correctPositions = new List<Vector2>();
//     private bool isGameComplete = false;
//
//     void Start()
//     {
//         InitializePuzzle();
//         if (resetButton != null)
//         {
//             resetButton.onClick.AddListener(ResetPuzzle);
//         }
//         winPanel.SetActive(false);
//     }
//
//     /// <summary>
//     /// 初始化拼图游戏
//     /// </summary>
//     void InitializePuzzle()
//     {
//         ClearPuzzle();
//         if (puzzleImage == null || puzzlePiecePrefab == null || puzzleContainer == null)
//         {
//             Debug.LogError("拼图初始化失败：缺少必要组件");
//             return;
//         }
//         CreatePuzzlePieces();
//         ShufflePieces();
//     }
//
//     /// <summary>
//     /// 创建拼图碎片
//     /// </summary>
//     void CreatePuzzlePieces()
//     {
//         float containerWidth = (puzzleContainer as RectTransform).rect.width;
//         float containerHeight = (puzzleContainer as RectTransform).rect.height;
//         float pieceWidth = containerWidth / gridColumns;
//         float pieceHeight = containerHeight / gridRows;
//         Vector2 startPos = new Vector2(-containerWidth / 2 + pieceWidth / 2, containerHeight / 2 - pieceHeight / 2);
//         int pieceIndex = 0;
//         for (int row = 0; row < gridRows; row++)
//         {
//             for (int col = 0; col < gridColumns; col++)
//             {
//                 GameObject pieceObj = Instantiate(puzzlePiecePrefab, puzzleContainer);
//                 RectTransform pieceRect = pieceObj.GetComponent<RectTransform>();
//                 pieceRect.sizeDelta = new Vector2(pieceWidth, pieceHeight);
//                 Vector2 correctPos = new Vector2(startPos.x + col * pieceWidth, startPos.y - row * pieceHeight);
//                 pieceRect.anchoredPosition = correctPos;
//                 correctPositions.Add(correctPos);
//                 PuzzlePiece piece = pieceObj.GetComponent<PuzzlePiece>();
//                 if (piece != null)
//                 {
//                     piece.Initialize(correctPos, pieceIndex, this);
//                     pieces.Add(piece);
//                 }
//                 if (puzzleImage != null)
//                 {
//                     SetupPieceImage(pieceObj, row, col, pieceWidth, pieceHeight);
//                 }
//                 pieceIndex++;
//             }
//         }
//     }
//
//     /// <summary>
//     /// 设置碎片图片
//     /// </summary>
//     void SetupPieceImage(GameObject pieceObj, int row, int col, float pieceWidth, float pieceHeight)
//     {
//         Image image = pieceObj.GetComponent<Image>();
//         if (image != null)
//         {
//             Sprite originalSprite = Sprite.Create(puzzleImage, new Rect(0, 0, puzzleImage.width, puzzleImage.height), new Vector2(0.5f, 0.5f));
//             int texWidth = puzzleImage.width / gridColumns;
//             int texHeight = puzzleImage.height / gridRows;
//             int x = col * texWidth;
//             int y = puzzleImage.height - (row + 1) * texHeight;
//             Texture2D pieceTexture = new Texture2D(texWidth, texHeight);
//             pieceTexture.SetPixels(puzzleImage.GetPixels(x, y, texWidth, texHeight));
//             pieceTexture.Apply();
//             image.sprite = Sprite.Create(pieceTexture, new Rect(0, 0, texWidth, texHeight), new Vector2(0.5f, 0.5f));
//         }
//     }
//
//     /// <summary>
//     /// 打乱拼图碎片
//     /// </summary>
//     void ShufflePieces()
//     {
//         foreach (PuzzlePiece piece in pieces)
//         {
//             piece.ResetPiece();
//         }
//         List<Vector2> shuffledPositions = new List<Vector2>(correctPositions);
//         System.Random rng = new System.Random();
//         int n = shuffledPositions.Count;
//         while (n > 1)
//         {
//             n--;
//             int k = rng.Next(n + 1);
//             Vector2 value = shuffledPositions[k];
//             shuffledPositions[k] = shuffledPositions[n];
//             shuffledPositions[n] = value;
//         }
//         for (int i = 0; i < pieces.Count; i++)
//         {
//             if (i < shuffledPositions.Count)
//             {
//                 pieces[i].GetComponent<RectTransform>().anchoredPosition = shuffledPositions[i];
//             }
//         }
//     }
//
//     /// <summary>
//     /// 检查并吸附碎片
//     /// </summary>
//     public void CheckSnap(PuzzlePiece piece)
//     {
//         if (isGameComplete) return;
//         float distance = Vector2.Distance(piece.GetComponent<RectTransform>().anchoredPosition, piece.correctPosition);
//         if (distance < snapThreshold)
//         {
//             piece.SnapToCorrectPosition();
//         }
//     }
//
//     /// <summary>
//     /// 检查拼图是否完成
//     /// </summary>
//     public void CheckPuzzleComplete()
//     {
//         if (isGameComplete) return;
//         foreach (PuzzlePiece piece in pieces)
//         {
//             float distance = Vector2.Distance(piece.GetComponent<RectTransform>().anchoredPosition, piece.correctPosition);
//             if (distance > 1f)
//             {
//                 return;
//             }
//         }
//         isGameComplete = true;
//         ShowWinMessage();
//     }
//
//     /// <summary>
//     /// 显示胜利消息
//     /// </summary>
//     void ShowWinMessage()
//     {
//         if (winPanel != null)
//         {
//             winPanel.SetActive(true);
//         }
//         if (winText != null)
//         {
//             winText.text = "恭喜！拼图完成！";
//         }
//     }
//
//     /// <summary>
//     /// 重置拼图
//     /// </summary>
//     public void ResetPuzzle()
//     {
//         isGameComplete = false;
//         winPanel.SetActive(false);
//         ShufflePieces();
//     }
//
//     /// <summary>
//     /// 清空拼图
//     /// </summary>
//     void ClearPuzzle()
//     {
//         foreach (PuzzlePiece piece in pieces)
//         {
//             if (piece != null && piece.gameObject != null)
//             {
//                 Destroy(piece.gameObject);
//             }
//         }
//         pieces.Clear();
//         correctPositions.Clear();
//     }
//
//     /// <summary>
//     /// 更新拼图图片（运行时修改）
//     /// </summary>
//     public void UpdatePuzzleImage(Texture2D newImage)
//     {
//         puzzleImage = newImage;
//         InitializePuzzle();
//     }
//
//     /// <summary>
//     /// 更新网格大小（运行时修改）
//     /// </summary>
//     public void UpdateGridSize(int rows, int columns)
//     {
//         gridRows = Mathf.Max(2, rows);
//         gridColumns = Mathf.Max(2, columns);
//         InitializePuzzle();
//     }
// }
//
// /// <summary>
// /// 程序入口
// /// </summary>
// public class Program
// {
//     public static string Main()
//     {
//         return "Unity拼图游戏工程代码已生成。包含PuzzleManager和PuzzlePiece脚本，实现了拖拽、自动吸附、胜利检测、UI提示功能，支持自定义图片与网格大小。请将脚本导入Unity项目使用。";
//     }
// }
