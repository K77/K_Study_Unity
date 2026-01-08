using UnityEngine;
using System.Collections;

public class TestEnityEditor : MonoBehaviour {

	// Use this for initialization
	void Start () {
		#if UNITY_ANDROID
		Debug.Log("这里是安卓设备^_^");
		#endif

		#if UNITY_IPHONE
		Debug.Log("这里是苹果设备>_<");
		#endif

		#if UNITY_STANDALONE_WIN
		Debug.Log("我是从Windows的电脑上运行的T_T");
		#endif        
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
