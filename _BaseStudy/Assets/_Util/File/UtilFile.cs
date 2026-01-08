using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using LitJson;
public class UtilFile
{
	public static string readFile(string url,System.Action<string> complete = null)
	{
		//StreamReader streamreader = new StreamReader(Application.dataPath + "/StreamingAssets/Map/MapObj.json");//读取数据，转换成数据流
		StreamReader streamreader = new StreamReader(url);
		string str = streamreader.ReadToEnd();
		streamreader.Close(); streamreader.Dispose();
		return str;
	}
	public static async void readFileA(string url, System.Action<string> complete = null)
	{
		StreamReader streamreader = new StreamReader(url);
		string readText = await streamreader.ReadToEndAsync();
		streamreader.Close(); streamreader.Dispose();
		if (complete != null)
			complete(readText);
	}
	public static string writeFile(string url,string txt)
	{
		File.WriteAllText(url, txt, Encoding.UTF8);
		return null;
	}
	//public static void SaveJson(object gameStatus) {
	//	//string json = JsonMapper.ToJson(gameStatus);
	//	string json = JsonUtility.ToJson(gameStatus,true);
	//	string savePath = Application.dataPath + "/StreamingAssets/Map/_MapObj.json";
	//	File.WriteAllText(savePath, json);//, Encoding.UTF8);
	//	Debug.Log("save:::" + savePath); }
}