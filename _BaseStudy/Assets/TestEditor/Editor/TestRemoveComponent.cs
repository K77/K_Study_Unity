using UnityEngine;
using UnityEditor;
using System.Collections;

public class TestRemoveComponent {
	[MenuItem("自定义菜单/删除组件")]
	static void Select(){
		//		Debug.Log ("Select clicked!!!");
		GameObject[] selObjs = Selection.gameObjects;
		for (int i = 0; i < selObjs.Length; i++) {
			Debug.Log (selObjs[i].name);
			deleteCom (selObjs [i]);
		}
	}

	static void deleteCom(GameObject prefab){
		ComponentToDel [] monoBehaviours = prefab.GetComponentsInChildren<ComponentToDel>(true);
		foreach(ComponentToDel monoBehaviour in monoBehaviours){
				GameObject.DestroyImmediate(monoBehaviour,true);
		}
		EditorUtility.SetDirty(prefab);
	}
}
