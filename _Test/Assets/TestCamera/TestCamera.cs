//建立第二个相机，设置 Clear Flags 属性为 Depth Only （深度模式）
using UnityEngine;
using System.Collections;

public class TestCamera : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		Camera.current.Render();
	}
}
