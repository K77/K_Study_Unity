using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhoneAdapter : SingleMono<PhoneAdapter>
{
	public float realWidth;
	public float realHeight;
	public bool lowLevel = false;

	public static float ratio = 1f;

	public override void Init(Action initComplete = null)
	{
		//Byte[] a = new Byte[10*1000*1000];
		Log.d("main1", "first log from main!!!");
		var camera = GameObject.Find("Main Camera").GetComponent<Camera>();
		float orthographicSize = camera.orthographicSize;
		Debug.Log("orthographicSize: "+ orthographicSize);
		base.Init(initComplete);
		realWidth = Screen.currentResolution.width;
		Debug.Log("realWidth: " + realWidth);
		realHeight = Screen.currentResolution.height;
		Debug.Log("realHeight: " + realHeight);
		ratio = realWidth / 1080f;
		camera.orthographicSize = realWidth;
#if UNITY_EDITOR
		ratio = realHeight / 1080f;
		camera.orthographicSize = realHeight;
#endif
		Debug.Log("systemMemorySize: " + SystemInfo.systemMemorySize);
		lowLevel = SystemInfo.systemMemorySize < 1000;
		inited = true;
	}
}
