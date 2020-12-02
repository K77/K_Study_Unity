//todo LoadAsset->异步的
//加载bundle加一个数组加载
//bundle依赖关系
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

class LoadTask
{
	public LoadTask(string bundleName, Action<AssetBundle> callback = null)
	{
		this.bundleName = bundleName;
		//this.assetName = assetName;
		this.callback = callback;
	}

	public string bundleName;
	public Action<AssetBundle> callback;

	internal AssetBundleCreateRequest request;
	public float getPercent() { return 0; }
	//public bool isDone() { return false; }
}

public class LoadBundleMgr : SingleMono<LoadBundleMgr>
{
	Dictionary<string, AssetBundle> dicBundle = new Dictionary<string, AssetBundle>();
	//一开始就需要下载配置文件, 所以不需要初始化, 或者说必须第一个初始化
	//public override void Init(Action initComplete = null)
	//{
	//}
	//Action<UnityEngine.Object> callback;
	List<LoadTask> listLoading = new List<LoadTask>();
	private const int CountMax = 3;
	private const int CountMin = 1;



	public void loadBundle(string _bundleName, Action<AssetBundle> callback = null)
	{
		string bundleName;
		if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXEditor)
			bundleName = _bundleName.Replace("/android/", "/ios/");
		else
			bundleName = _bundleName;

		if (dicBundle.ContainsKey(bundleName))
		{
			callback(dicBundle[bundleName]);
			return;
		}
		foreach (var loading in listLoading)
		{
			if (bundleName.Equals(loading.bundleName))
			{
				Debug.LogError("bundle正在加载中");
				return;
			}
		}
		if (dicBundle.Keys.Count > CountMax)
		{
			while (dicBundle.Keys.Count > CountMin)
			{
				var iterator = dicBundle.Keys.GetEnumerator();
				iterator.MoveNext();
				string key = iterator.Current;
				AssetBundle bundle = dicBundle[key];
				bundle.Unload(false);
				dicBundle.Remove(key);
			}
		}
		LoadTask load = new LoadTask(bundleName, callback);
		listLoading.Add(load);
		load.request = AssetBundle.LoadFromFileAsync(_Global.DataPath + bundleName);
	}
	public void loadAsset(string bundleName, string assetName, Action<GameObject> callback = null)
	{
		loadBundle(bundleName, delegate (AssetBundle ab)
		{
			if (ab == null)
			{
				Debug.LogError("AssetBundle cant be loaded: "+bundleName);
				return;
			}

			UnityEngine.Object obj = ab.LoadAsset(assetName);
			if (obj == null)
			{
				Debug.LogError("Asset cant be loaded: " + bundleName+", "+assetName);
				return;
			}
			callback(GameObject.Instantiate(obj) as GameObject);
		});
	}

	public GameObject getPredefine(string name)
	{
		GameObject pre = GameObject.Find("Pre");
		Transform module =  pre.transform.Find(name);
		if (module != null)
		{
			GameObject go = GameObject.Instantiate(module.gameObject);
			go.SetActive(true) ;
			return go;
		}
			return null;
	}

	private void Update()
	{
		for (int i = listLoading.Count - 1; i >= 0; i--)
		{
			if (listLoading[i].request.isDone)
			{
				LoadTask task = listLoading[i];
				dicBundle.Add(task.bundleName, task.request.assetBundle);
				listLoading.RemoveAt(i);
				task.callback(task.request.assetBundle);
			}
		}
	}
}
