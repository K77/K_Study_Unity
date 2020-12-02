using UnityEngine;
using System.Collections;

public class TestThis : MonoBehaviour {

	// Use this for initialization
	void Start () {
		string str1 = "str1";
		string str2 = "str2";
		Debug.Log (str1.addStr(str2));
		Debug.Log (this.GetType().Name);
	}
	
	// Update is called once per frame
	void Update () {		
	}
}
