using UnityEngine;
using System.Collections;

public class TestSceneUI : MonoBehaviour {
	static public GameObject root;
	public GameObject player;
	public GameObject nameUI;
	public Camera UICamera;
	// Use this for initialization
	void Start () {
		root = GameObject.Find ("Canvas");
		for (int i = 0; i < 1000; i++) {
			GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
			cube.AddComponent<Rigidbody>();
			cube.AddComponent<SceneObj>();
			cube.transform.position = new Vector3(0, 0, 0);
			cube.name = "obj" + i;

//			GameObject obj = new GameObject ();
//			obj.AddComponent<SceneObj> ();
//			obj.name = "obj" + i;
		}
	}
	
	// Update is called once per frame
	void Update () {
		Vector2 player2DPosition = Camera.main.WorldToScreenPoint(player.transform.position);  
		nameUI.transform.position = player2DPosition;
//		name.transform.position = UICamera.ScreenToWorldPoint(player2DPosition);// + new Vector2(xOffset, yOffset);  
//		Debug.Log(name.transform.position);
	}
}
