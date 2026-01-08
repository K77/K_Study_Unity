using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SceneObj : MonoBehaviour {
	private GameObject text;
	private Text txtName;
	// Use this for initialization
	void Start () {
		Object obj = Resources.Load("Text", typeof(GameObject));
		text = Instantiate(obj) as GameObject;
		text.transform.parent = TestSceneUI.root.transform;
		txtName = text.GetComponent<Text> ();
		txtName.text = this.name;
//		text = new GameObject ();
//		text.transform.parent = TestSceneUI.root.transform;
//		txtName = text.AddComponent<Text> ();
//		txtName.text = this.name;
//		text.layer = LayerMask.NameToLayer ("UI");
	}
	
	// Update is called once per frame
	void Update () {
		Vector2 player2DPosition = Camera.main.WorldToScreenPoint(this.transform.position);  
		text.transform.position = player2DPosition;
	}
}
