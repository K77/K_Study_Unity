using UnityEngine;
using System.IO;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;

public class TestPackRoleSplit  {
	static List<GameObject> roleListForPack = new List<GameObject>();
	[MenuItem("打包/人物")]
	static void Execute(){
		if (BuildRole ()) {
			Debug.Log ("打包完成！！");
		}
		roleListForPack.Clear ();
	}
	static bool BuildRole(){
		selectObjForPack ();
		for (int i = 0; i < roleListForPack.Count; i++) {
			PackBone (roleListForPack [i]);
//			PackMesh (roleListForPack[i]);
			PackAni (roleListForPack[i]);
		}
		return true;
	}
	static void selectObjForPack(){
		GameObject[] selectObjs = Selection.gameObjects;
		roleListForPack.AddRange (selectObjs);
	}
	static void PackMesh(GameObject gObj){
		GameObject objClone = GameObject.Instantiate (gObj);
		SkinnedMeshRenderer[] skinMeshes = objClone.GetComponentsInChildren<SkinnedMeshRenderer> (true);//蒙皮的网格渲染器
		Transform[] boneTrans = objClone.GetComponentsInChildren<Transform> (true);
		foreach (SkinnedMeshRenderer smr in skinMeshes) {
			if (smr == null || smr.sharedMesh == null || smr.bones == null)//非运行时只能用这个
				continue;
//			string smrName = smr.name;
//			string parentName = gObj.name;
//			if (smrName != parentName) {
//				Debug.LogError (parentName+": 子节点和父节点名称不一致");
//				smrName = parentName;
//			}
			GameObject smrClone = GameObject.Instantiate (smr.gameObject);
			if (smrClone.transform.parent != null) {
				GameObject smrParent = smrClone.transform.parent.gameObject;
				smrClone.transform.parent = null;
				GameObject.DestroyImmediate (smrParent);////////////////////////////////////////////////////////////////
			}
			Renderer render = smrClone.GetComponent<Renderer> ();
			if (render == null)
				continue;
			render.sharedMaterials = new Material[1];//非运行时只能用这个

			string str = string.Empty;
			BoneIndex bone = smrClone.AddComponent<BoneIndex> ();
			foreach (Transform trans in smr.bones) {
				for (int i = 0; i < boneTrans.Length; i++) {
					if (trans.name != boneTrans [i].name)
						continue;
					if (string.IsNullOrEmpty (str))
						str = i.ToString ();
					else
						str += (";" + i.ToString ());
					break;					
				}
			}
			bone.boneIndex = str;

			packPrefab (smrClone, gObj.name, "mesh");
		}
	}
	//todo
	static void PackAni(GameObject gObj){
//		string assetPaths = AssetDatabase.GetAllAssetPaths ();
//		string assetPathsss = AssetDatabase.GetAssetPath (Selection.activeGameObject);
//		Debug.Log (assetPathsss);
		string[] ass = {AssetDatabase.GetAssetPath (gObj)};
		string[] deps = AssetDatabase.GetDependencies (ass);

		List<string> mTemData = new List<string> ();

		foreach (string assetPath in deps) {
			string extension = System.IO.Path.GetExtension (assetPath).ToLower ();
			if (extension == ".fbx" || extension == ".controller") {
				string fileName = System.IO.Path.GetFileNameWithoutExtension (assetPath).ToLower ();
				if (extension == ".controller") {
					mTemData.Add (assetPath);
					string fileDir = System.IO.Path.GetDirectoryName (assetPath).ToLower ();
					mTemData.Add (string.Format ("{}/{}.overrideController",fileDir,fileName));
				}
				if (fileName.Contains ("@"))
					mTemData.Add (assetPath);
			}
		}
		foreach(string filePath in mTemData){
			string fileName = System.IO.Path.GetFileName (filePath);
		}
	}
//	static void PackTexture(GameObject gObj){}
	static void PackMaterial(GameObject gObj){}
	static void PackBone(GameObject gObj){
		if (gObj == null)
			return;		
		GameObject objClone = GameObject.Instantiate (gObj);
		SkinnedMeshRenderer[] skinMeshes = objClone.GetComponentsInChildren<SkinnedMeshRenderer> (true);//蒙皮的网格渲染器
//		Transform[] boneTrans = objClone.GetComponentsInChildren<Transform> (true);
		foreach (SkinnedMeshRenderer smr in skinMeshes) {
			if (smr.name != objClone.name && smr.sharedMesh != null){//非运行时只能用这个
				Object.DestroyImmediate (smr);
			}
			else if(smr.gameObject.transform.parent){
				Object.DestroyImmediate (smr.gameObject);
			}
		}
		Animator animator = objClone.GetComponent<Animator> ();
		if (animator != null) {
			animator.runtimeAnimatorController = null;
			animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		packPrefab (objClone, gObj.name+"_base", "Bone");
		Object.DestroyImmediate (objClone);
	}


	static void packPrefab(GameObject gObj,string name,string folder){
		string filePath = string.Format ("Assets/Resources/Role/{0}/{1}{2}",folder,name,".prefab");
		if (File.Exists (filePath)) {
			File.Delete (filePath);
		}
		UnityEngine.Object obj = PrefabUtility.CreateEmptyPrefab (filePath);
		PrefabUtility.ReplacePrefab (gObj,obj);
	}
}
