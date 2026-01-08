//From K
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
public class InfiniteScrollH : MonoBehaviour, IEndDragHandler
{
	ScrollRect scrollRect;
	public GameObject item;
	public GameObject back;
	private float viewHeight = 1920f;
	private float pageWidth = 1080f;
	int allItemCount;
	int realItemCount;
	RectTransform content;
	List<GameObject> listItem = new List<GameObject>();
	private System.Action<int, GameObject> setPageInfo;

	private float rise_time = 0.12f;
	private bool moving = false;

	private float move_start_time = 0f;  // 本次升降开始时刻
	private float move_last_time = 0f;  // 本次升降已用时长

	Vector2 content_start_pos;
	Vector2 content_end_pos;
	Vector2 content_current_pos;

	public void Init(int allItemCount, System.Action<int, GameObject> setInfo, GameObject pre = null, int layerInd = 0, int pageWidth = 1080)
	{
		scrollRect = gameObject.GetComponent<ScrollRect>();
		RectTransform viewport = gameObject.transform.Find("Viewport") as RectTransform;
		content = gameObject.transform.Find("Viewport/Content") as RectTransform;
		this.viewHeight = viewport.rect.height;
		this.allItemCount = allItemCount;
		if (setInfo == null)
			return;
		setPageInfo = setInfo;
		realItemCount = allItemCount;// Mathf.CeilToInt(viewHeight / this.pageWidth) + 2;
		indexBase = 0;// (layerInd == 0 ? 0 : layerInd - 1);
		if (pre != null)
			item = pre;
		if (item != null)
		{
			for (int i = 0; i < realItemCount; i++)
			{
				GameObject temp = GameObject.Instantiate(item, content);
				temp.name = item.name + i;
				temp.SetActive(true);
				(temp.transform as RectTransform).anchoredPosition = new Vector2((i + indexBase) * this.pageWidth, _Global.CanvasHight<=1800?-20:0);

                //temp.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
                //(temp.transform as RectTransform).anchoredPosition = new Vector2((temp.transform as RectTransform).anchoredPosition.x + 54, (temp.transform as RectTransform).anchoredPosition.y + 96);
                if (_Global.CanvasHight <= 1800)
				{
					temp.transform.localScale = new UnityEngine.Vector3(1, 0.97f,1)/* * 0.9f*/;
				}
				listItem.Add(temp);
			}
		}
		setItemCount(allItemCount);
		SetContentPos(layerInd* pageWidth);
		scrollRect.onValueChanged.AddListener(ScrollListen);
        CurIndex = layerInd;
	}

	public void SetContentPos(float pos_x = 0, bool animation = false)
	{
		if (!animation)
		{
			content.anchoredPosition = new Vector2(pos_x, 0);
            CurIndex = -(int)pos_x / 1080;
        }
		else
		{
			StartMovingToPos(pos_x);
		}
	}

	private void StartMovingToPos(float pos_x)
	{
		if (content == null)
			return;
		moving = true;

		move_start_time = Time.realtimeSinceStartup;
		move_last_time = 0f;

		content_start_pos = content.anchoredPosition;
		content_end_pos = new Vector2(pos_x, 0);

		scrollRect.movementType = ScrollRect.MovementType.Unrestricted;
	}

	private void Update()
	{
		if (content == null)
			return;
		(back.transform as RectTransform).anchoredPosition = new Vector2(content.anchoredPosition.x / 2 - 540, 1200);
		//if (moving)
		//{
		//	move_last_time = Time.realtimeSinceStartup - move_start_time;
		//	if (move_last_time > rise_time)
		//	{
		//		move_last_time = rise_time;
		//	}
		//	float perc = move_last_time / rise_time;

		//	content_current_pos = Vector2.Lerp(content_start_pos, content_end_pos, perc);
		//	content.anchoredPosition = content_current_pos;
		//}

		//if (moving && content_current_pos.y == content_end_pos.y)
		//{
		//	if (content_current_pos.y <= 0f) // content 的第一层不能悬在上面（Elastic 会强制拖拽回底部）
		//	{
		//		scrollRect.movementType = ScrollRect.MovementType.Clamped;
		//	}
		//	moving = false; // 移动到目标位置，关闭移动开关，停止移动
		//}

		//多指操作禁用滑动
		if (Input.touchCount > 1)
		{
			if (scrollRect != null)
			{
				scrollRect.vertical = false;
				scrollRect.horizontal = false;
			}
		}
		else
		{
			if (scrollRect != null)
			{
				//scrollRect.vertical = true;
				scrollRect.horizontal = true;
			}
		}
	}

	public void setItemCount(int count)
	{
		allItemCount = count;
		content.sizeDelta = (new Vector2(pageWidth * allItemCount, 1920));
		for (int i = 0; i < realItemCount; i++)
		{
			if (i + indexBase < allItemCount)
			{
				Debug.Log("i + indexBase:" + (i + indexBase) + ", allItemCount: " + allItemCount);
				setPageInfo(i + indexBase, listItem[i]);
				listItem[i].SetActive(i + indexBase < allItemCount);
			}
		}
	}

	float lastY;
	float thisY;
	int indexBase = 0;
	bool goRight = true;
	private void ScrollListen(Vector2 pos)
	{
		thisY = (-content.anchoredPosition.x);
		//Debug.Log("thisY: " + thisY);
		if (thisY > lastY)
		{
			//Debug.Log("right");
			goRight = true;
		}
		else
		{
			//Debug.Log("left");
			goRight = false;
		}
		//GameObject temp = null;

		//if (thisY < lastY)// 把最上面的挪到最下面
		//{
		//	if (indexBase > 0 && (listItem[listItem.Count - 1].transform).localPosition.y - thisY > viewHeight)
		//	{
		//		temp = listItem[listItem.Count - 1];
		//		(temp.transform as RectTransform).anchoredPosition = new Vector2(0, temp.transform.localPosition.y - layerHeight * listItem.Count);
		//		listItem.RemoveAt(listItem.Count - 1);
		//		listItem.Insert(0, temp);
		//		indexBase--;
		//		setLayerInfo(indexBase, temp);
		//	}
		//}
		//else// 把最下面的挪到最上面
		//{
		//	if (indexBase < allItemCount - realItemCount && (listItem[0].transform).localPosition.y - thisY < -(layerHeight * 2))
		//	{
		//		temp = listItem[0];
		//		(temp.transform as RectTransform).anchoredPosition = new Vector2(0, temp.transform.localPosition.y + layerHeight * listItem.Count);
		//		listItem.RemoveAt(0);
		//		listItem.Add(temp);
		//		indexBase++;
		//		setLayerInfo(indexBase + realItemCount - 1, temp);
		//	}
		//}
		lastY = thisY;
		//if (temp != null)
		//	temp.SetActive(true);
	}


	private float formalPosX = 0;
	private float currentPosX = 0;
	private float halfItemLength = 540f;
	public float itemWidth = 1080f;
	public int CurIndex { get; private set; }
	public void OnEndDrag(PointerEventData eventData)
	{
		this.scrollRect.StopMovement();
		Vector2 afterDragPagePos = this.content.transform.localPosition;
		currentPosX = afterDragPagePos.x; //当前拖动的位置  负
										  //CurIndex = Mathf.CeilToInt((Mathf.Abs(currentPosX) + itemWidth / 2) / itemWidth);
		if (scrollRect.horizontalNormalizedPosition < 0)
		{
			CurIndex = 0;
			return;
		}
		if (scrollRect.horizontalNormalizedPosition > 1)
		{
			CurIndex = allItemCount - 1;
			return;
		}
		int count = (int)(Mathf.Abs(currentPosX) / itemWidth);

		var targetPos = -(float)(count * itemWidth);

		if (((float)(count * itemWidth + halfItemLength*(goRight?0.5f:1.5f))) < Mathf.Abs(currentPosX)) //移动不超过一半
		{
			targetPos = -(float)((count+1) * itemWidth);
		}
		formalPosX = targetPos;
		CurIndex = Mathf.RoundToInt(Mathf.Abs(targetPos) / itemWidth);
		this.content.DOLocalMoveX(targetPos, .2f);
	}
	public void dispose() {
		foreach (var go in listItem) {
			if (go!=null)
			{
				GameObject.DestroyImmediate(go);
			}
		}
		listItem.Clear();
		scrollRect.onValueChanged.RemoveListener(ScrollListen);
	}
}