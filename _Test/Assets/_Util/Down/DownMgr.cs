using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
//需要判断urls内部有没有重复下载的内容
//todo 版本管理, 返回加载进度
[System.Serializable]
public class ConfInit{	public string[] AllConf; }

public class DownMgr : SingleMono<DownMgr>
{
    bool extendfromStream = false;
	ConfInit confInit;

    public override void Init(Action initComplete = null)
    {
        base.Init(initComplete);
        BeginDown(true, delegate () { confInit = null; inited = true; });
    }

    public void BeginDown(bool fromLocal = true, Action initComplete = null)
    {
        base.Init(initComplete);
        extendfromStream = fromLocal;
        StartCoroutine(downTheList(delegate (string txt) {
            confInit = JsonUtility.FromJson<ConfInit>(txt);
            StartCoroutine(updateConfig());
        }));
    }

    IEnumerator updateConfig()
	{
		List<string> loading = new List<string>();
		loading.AddRange(confInit.AllConf);
		if (!Directory.Exists(Application.persistentDataPath+ "/Configs"))
		{
			Directory.CreateDirectory(Application.persistentDataPath + "/Configs");
		}
        if (!Directory.Exists(Application.persistentDataPath + "/Configs/languages"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/Configs/languages");
        }
        foreach (var url in confInit.AllConf)
		{
			string[] arr = url.Split('|');
			string fileUrl = "/Configs/" + arr[0] + ".json";
            int ver = arr.Length > 1 ? Convert.ToInt32(arr[arr.Length - 1]) : 0;
			WWW loadDB;
			int oldVer = PlayerPrefs.GetInt(fileUrl);
            if (ver == 0 || !System.IO.File.Exists(Application.persistentDataPath + fileUrl) || oldVer < ver)
			{
                
                if (extendfromStream) {
                    //Debug.Log(Application.streamingAssetsPath + "/Configs/" + arr[0] + ".json~~~~~~~~~~~~~~~~~~~");
#if UNITY_EDITOR_OSX || UNITY_IOS
                    loadDB = new WWW("file://" + Application.streamingAssetsPath + fileUrl);
#else
                    loadDB = new WWW(Application.streamingAssetsPath + fileUrl);
#endif
                }
                else
                    loadDB = new WWW(_Global.resRoot + fileUrl);
				while (!loadDB.isDone)
				{
					yield return null;
				}
				if (loadDB == null || string.IsNullOrEmpty(loadDB.text))
					throw new System.ArgumentNullException();
				else
				{
					if (System.IO.File.Exists(Application.persistentDataPath + fileUrl))
						System.IO.File.Delete(Application.persistentDataPath + fileUrl);
					File.WriteAllBytes(Application.persistentDataPath + fileUrl, loadDB.bytes);
					PlayerPrefs.SetInt(fileUrl, ver);
				}
			}
			
			loading.Remove(url);
			if (loading.Count == 0)
			{
				if (initComplete != null)
					initComplete();
			}
		}
	}

	private IEnumerator downTheList(Action<string> callback, string url = "")
	{
		if (string.IsNullOrEmpty(url))
		{
			if (extendfromStream)
#if UNITY_EDITOR_OSX || UNITY_IOS
		        url = "file://"+Application.streamingAssetsPath + "/Configs/_ConfList.json";
#else
				url = Application.streamingAssetsPath + "/Configs/_ConfList.json";
#endif
			else url = _Global.resRoot+ "/Configs/_ConfList.json";
		}
		WWW www = new WWW(url);
		yield return www;
		if (www != null && !string.IsNullOrEmpty(www.text))
			callback(www.text);
		else
			throw new System.ArgumentNullException();
	}
}