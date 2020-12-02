//skybox必须为空，否则透明部分不会消失
//默认天空盒在菜单栏Window属性下，选中Lighting修改
using UnityEngine;
using System.Collections;

public class TestShadow : MonoBehaviour {

	public RenderTexture t;        

	void Update () {
		GetComponent<Renderer>().material.mainTexture = t;
	}

	void OnGUI()
	{
		GUI.DrawTexture(new Rect(0,0,100,100),t);
	}
}