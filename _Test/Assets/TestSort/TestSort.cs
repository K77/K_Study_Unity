using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestSort : MonoBehaviour
{
	public Texture buttonTexture;
	//string strArr = "48,13,22,9,52,50,5,44,33,18,1,19,25,23,16,41,11,8,15,10,45,7,14,35,40,26,21,17,6,39,38,46,28,34,27,47,51,43,42,12,3,29,24,20,37,2,36,4,49,32,31,30";
	//List<BaseSort> listSort = new List<BaseSort>();
	//List<int> listInt = new List<int>();
	int[] arr = { 48, 13, 22, 9, 52, 50, 5, 44, 33, 18, 1, 19, 25, 23, 16, 41, 11, 8, 15, 10, 45, 7, 14, 35, 40, 26, 21, 17, 6, 39, 38, 46, 28, 34, 27, 47, 51, 43, 42, 12, 3, 29, 24, 20, 37, 2, 36, 4, 49, 32, 31, 30 };
	void Start()
	{
		//string[] arr = strArr.Split(',');
		//foreach (var str in arr)
		//{
		//	listInt.Add(int.Parse(str));
		//}
		foreach (var i in arr)
		{
			Debug.Log(i);
		}
	}

    // Update is called once per frame
    void Update()
    {
        
    }
	private void OnGUI()
	{
		var buttonHeight = 80;
		var buttonWidth = (Screen.width) / 5.0f;
		var buttonY = (Screen.height - buttonHeight);
		var buttonY_2 = (Screen.height - 2 * buttonHeight - 5);

		GUIStyle fontStyle = new GUIStyle();
		fontStyle.alignment = TextAnchor.MiddleCenter;
		fontStyle.fontSize = 37;
		fontStyle.normal.textColor = Color.white;
		fontStyle.normal.background = (Texture2D)buttonTexture;
		if (GUI.Button(new Rect(0, 0, buttonWidth, 80), "希尔", fontStyle))
		{
			var sort = new ShellSort();
			sort.Sort(arr);
			string strTmp = "";
			foreach (var tmp1 in arr)
			{
				strTmp += (tmp1 + ",");
			}
			Debug.Log(strTmp);
		}
		if (GUI.Button(new Rect(0, 100, buttonWidth, 80), "堆", fontStyle))
		{
			var sort = new HeapSort();
			var arr1=sort.Sort(arr);
			string strTmp = "";
			foreach (var tmp1 in arr1)
			{
				strTmp += (tmp1 + ",");
			}
			Debug.Log(strTmp);
		}
		if (GUI.Button(new Rect(0, 200, buttonWidth, 80), "快速", fontStyle))
		{
			var sort = new QuickSort();
			sort.Sort(arr);
			string strTmp = "";
			foreach (var tmp1 in arr)
			{
				strTmp += (tmp1 + ",");
			}
			Debug.Log(strTmp);
		}
		if (GUI.Button(new Rect(0, 300, buttonWidth, 80), "归并", fontStyle))
		{
			var sort = new MergeSort();
			var arr1 = sort.Sort(arr);
			string strTmp = "";
			foreach (var tmp1 in arr1)
			{
				strTmp += (tmp1 + ",");
			}
			Debug.Log(strTmp);
		}
	}
}