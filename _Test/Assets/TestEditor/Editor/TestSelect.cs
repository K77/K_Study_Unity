using UnityEngine;
using UnityEditor;
using System.Collections;

public class TestSelect {
	[MenuItem("自定义菜单/选择")]
	static void Select(){
//		Debug.Log ("Select clicked!!!");
		GameObject[] selObjs = Selection.gameObjects;
		for (int i = 0; i < selObjs.Length; i++) {
			Debug.Log (selObjs[i].name);
		}

	}
}
