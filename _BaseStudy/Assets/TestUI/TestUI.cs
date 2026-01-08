//UI核心问题
//UI3D
//scale
//UI特效层级
//UI特效剪裁
//list（scroll view）内部位置关系

using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TestUI : MonoBehaviour {
	public Button btn;
	// Use this for initialization
	void Start () {
		//btn.enabled = false;
		Debug.Log("~~~~~~~~~~~~~~~~~"+Application.persistentDataPath);
		btn.interactable = false;//置灰
		log();
		logN();
	}
	
	// Update is called once per frame
	void Update()
	{
		Debug.Log(btn.transform.position.y);
	}

	void log()
	{
		Log.d("nihao", "asdfasdfasdfasdfasdfasdfasdfads");
		Log.d("aaa","adfadfadfasdfasdfdd");
		Log.d("jizongjiang","adsfasdfasdfasdfasdfdasfddfasd");
		Log.d("jizongjiang1","adsfasdfasdfasdfasdfdasfddfasd");
		Log.d("jizongjiang2","adsfasdfasdfasdfasdfdasfddfasd");
		Log.d("jizongjiang3","adsfasdfasdfasdfasdfdasfddfasd");
		Log.d("jizongjiang4","adsfasdfasdfasdfasdfdasfddfasd");
		Log.d("jizongjiang6","adsfasdfasdfasdfasdfdasfddfasd");

	}

	private void OnGUI()
	{
		        if (GUI.Button(new Rect(20, 20, 80, 44), "Test"))
                 {
	                 btn.GetComponent<RectTransform>().sizeDelta = new Vector2(1536-72,btn.GetComponent<RectTransform>().sizeDelta.y);
                 }
	}

	void logN()
	{
		Log.d("nnnn", "asdfasdfasdfasdfasdfasdfasdfads");
	}
}
