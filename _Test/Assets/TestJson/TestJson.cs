using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

//目前Unity自带的json还不能直接把字符串处理成hash或者是dic
//https://gameinstitute.qq.com/community/detail/128931
[Serializable]
public class InputData 
{
	public List<InputDataEntry> tag_list;
	public string strategy;
}

[Serializable]
public class InputDataEntry
{
	public List<string> pic_list;
	public string icon;
	public string name;
}
public class TestJson : MonoBehaviour
{
	
	// Use this for initialization
	void Start () {
		var t = Resources.Load("recommend_todaytag") as TextAsset;  
		string s = t.text;                     
//		Player player = new Player ();
//		string json = JsonUtility.ToJson (player);
//		Object obj = JsonUtility.FromJson<Object> (json);
//		string chinese = "你好吗";
//		Debug.Log (chinese.Length*2);
//		string strP = JsonUtility.ToJson (player);
//		Debug.Log(strP);
//		JsonUtility.FromJson<Hashtable> (strP);


		TimeCostDetector.GetCost(delegate { var b = JsonUtility.FromJson<InputData>(s);});

		TimeCostDetector.GetCost(delegate { var a = JsonConvert.DeserializeObject<TodayRecommendTagMeta>(s);});

	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
