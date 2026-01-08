using UnityEngine;
using System.Collections;
//测试摧毁一个gameobj的时候，它上面的component是不是全部被摧毁了
//结果就是同时被摧毁了
public class TestObj : MonoBehaviour {

	GameObject obj;
	ScriptToAdd script;
	ScriptToAdd script1;
	// Use this for initialization
	void Start () {
		obj = new GameObject ("obj");
		script = obj.AddComponent<ScriptToAdd> ();
		GameObject obj1 = new GameObject ("obj1");
		obj1.transform.parent = obj.transform;
		script1  = obj1.AddComponent<ScriptToAdd> ();
	}
	
	// Update is called once per frame
	void Update () {
	
	}
	void OnGUI()
	{
		if (GUI.Button(new Rect(0, 0, 100, 50), "第一个Button"))
		{
			GameObject.Destroy (script.gameObject);
			Debug.Log("第一个Button被点击了！");
		}

		if (GUI.Button(new Rect(0, 70, 100, 50), "第二个Button"))
		{
			Debug.Log (script == null);

			Debug.Log (script1 == null);
			Debug.Log("第二个Button被点击了！");
		}
	}
}
