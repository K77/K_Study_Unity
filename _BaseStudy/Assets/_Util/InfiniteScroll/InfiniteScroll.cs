//From K
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfiniteScroll : MonoBehaviour
{
    ScrollRect scrollRect;
    public GameObject item;
    private float viewHeight = 1920f;
    private float layerHeight = 580f;
    int allItemCount;
    int realItemCount;
    RectTransform content;
    List<GameObject> listItem = new List<GameObject>();
    private System.Action<int, GameObject> setLayerInfo;

    private float rise_time = 0.12f;
    private bool moving = false;

    private float move_start_time = 0f;  // 本次升降开始时刻
    private float move_last_time = 0f;  // 本次升降已用时长

    Vector2 content_start_pos;
    Vector2 content_end_pos;
    Vector2 content_current_pos;

    public void Init(int allItemCount, int layerHeight, System.Action<int, GameObject> setInfo, GameObject pre = null, int layerInd = 0)
    {
		scrollRect = gameObject.GetComponent<ScrollRect>();
        RectTransform viewport = gameObject.transform.Find("Viewport") as RectTransform;
        content = gameObject.transform.Find("Viewport/Content") as RectTransform;
        this.viewHeight = viewport.rect.height;
        this.allItemCount = allItemCount;
        this.layerHeight = layerHeight;
        if (setInfo == null)
            return;
        setLayerInfo = setInfo;
        realItemCount = Mathf.CeilToInt(viewHeight / layerHeight) + 2;
		indexBase = (layerInd == 0?0:layerInd-1);
		if (pre != null)
			item = pre;
		if (item != null)
        {
            for (int i = 0; i < realItemCount; i++)
            {
                GameObject temp = GameObject.Instantiate(item, content);
                temp.name = item.name + i;
                //temp.transform.SetParent(content);
                //temp.transform.localScale = Vector3.one;

                (temp.transform as RectTransform).anchoredPosition = new Vector2(0, (i+ indexBase) * layerHeight);
                listItem.Add(temp);
            }
        }
        setItemCount(allItemCount);
        SetContentPos(layerInd);
        scrollRect.onValueChanged.AddListener(ScrollListen);
    }

    public void SetContentPos(int layerInd, bool animation = false)
    {
        SetContentPos(-layerHeight * layerInd, animation);
    }

    public void SetContentPos(float pos_y = 0, bool animation = false)
    {
        if (!animation)
        {
            content.anchoredPosition = new Vector2(0, pos_y);
        }
        else
        {
            StartMovingToPos(pos_y);
        }
    }

    private void StartMovingToPos(float pos_y)
    {
		if (content == null)
			return;
        moving = true;

        move_start_time = Time.realtimeSinceStartup;
        move_last_time = 0f;

        content_start_pos = content.anchoredPosition;
        content_end_pos = new Vector2(0, pos_y);

        scrollRect.movementType = ScrollRect.MovementType.Unrestricted;
    }

    private void Update()
    {
        if (content == null)
            return;
        if (moving)
        {
            move_last_time = Time.realtimeSinceStartup - move_start_time;
            if (move_last_time > rise_time)
            {
                move_last_time = rise_time;
            }
            float perc = move_last_time / rise_time;

            content_current_pos = Vector2.Lerp(content_start_pos, content_end_pos, perc);
            content.anchoredPosition = content_current_pos;
        }

        if (moving && content_current_pos.y == content_end_pos.y)
        {
            if (content_current_pos.y <= 0f) // content 的第一层不能悬在上面（Elastic 会强制拖拽回底部）
            {
                scrollRect.movementType = ScrollRect.MovementType.Clamped;
            }
            moving = false; // 移动到目标位置，关闭移动开关，停止移动
        }

        //多指操作禁用滑动
        if (Input.touchCount > 1)
        {
            if (scrollRect != null)
            {
                scrollRect.vertical = false;
            }
        }
        else
        {
            if (scrollRect != null)
            {
                scrollRect.vertical = true;
            }
        }
    }


    public void setItemCount(int count)
    {
        allItemCount = count;
        content.sizeDelta = (new Vector2(0, layerHeight * allItemCount));
        for (int i = 0; i < realItemCount; i++)
        {
			if (i + indexBase < allItemCount) {
				Debug.Log("i + indexBase:" + (i + indexBase) + ", allItemCount: " + allItemCount);
				setLayerInfo(i + indexBase, listItem[i]);
				listItem[i].SetActive(i + indexBase < allItemCount);
			}
        }
    }

    float lastY;
    float thisY;
    int indexBase = 0;
    private void ScrollListen(Vector2 pos)
    {
        thisY = (-content.anchoredPosition.y);
		GameObject temp = null;

		if (thisY < lastY)// 把最上面的挪到最下面
        {
            if (indexBase > 0 && (listItem[listItem.Count - 1].transform).localPosition.y - thisY > viewHeight)
            {
				temp = listItem[listItem.Count - 1];
                (temp.transform as RectTransform).anchoredPosition = new Vector2(0, temp.transform.localPosition.y - layerHeight * listItem.Count);
                listItem.RemoveAt(listItem.Count - 1);
                listItem.Insert(0, temp);
                indexBase--;
                setLayerInfo(indexBase, temp);
            }
        }
        else// 把最下面的挪到最上面
        {
            if (indexBase < allItemCount - realItemCount && (listItem[0].transform).localPosition.y - thisY < -(layerHeight * 2))
            {
                temp = listItem[0];
                (temp.transform as RectTransform).anchoredPosition = new Vector2(0, temp.transform.localPosition.y + layerHeight * listItem.Count);
                listItem.RemoveAt(0);
                listItem.Add(temp);
                indexBase++;
                setLayerInfo(indexBase + realItemCount - 1, temp);
            }
        }
        lastY = thisY;
		if (temp != null)
			temp.SetActive(true);
    }
}