//测试输出mono版本
using UnityEngine;
using System;
using System.Collections;
using System.Reflection;

public class TestMono : MonoBehaviour {

	// Use this for initialization
	void Start () {
		Type type = Type.GetType("Mono.Runtime");
		if (type != null)
		{
			MethodInfo info = type.GetMethod("GetDisplayName", BindingFlags.NonPublic | BindingFlags.Static);

			if (info != null)
				Debug.Log(info.Invoke(null, null));
		}
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
