//delegate 不能有默认参数
using UnityEngine;
using System.Collections;

public class TestDelegate : MonoBehaviour {
	//public delegate void VoidDelegate(GameObject go,string id = null);
	//public VoidDelegate onClick;
	// Use this for initialization
	void Start () {
		GameObject go = new GameObject ();
		UIEventListener.Get (go).onClick = onClick;
	}

	void onClick(GameObject go){
		Debug.Log (go.name);
	}

	// Update is called once per frame
	void Update () {
	
	}
}
