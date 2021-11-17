using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _Global
{
    //0: 2019/2/26 新版本更新;
	public static int version = 0;
	public static bool UseMain = false;
	public static string httpRoot = "";
	public static bool develop = true;
	public static bool LocalMode = true;
    public static bool UpgradeMode = false;

	public static float CanvasWidth { get { return 1080; } }
	public static float CanvasHight { get; private set; }
    public static bool IsDoubleLongScreen { get; private set; }
    public static int memSize;
#if UNITY_EDITOR
	//正式在线地址https://solitaireconfig.s3.amazonaws.com/bg/bg10.jpg
	public static string resRoot = "https://solitaireconfig.s3.amazonaws.com";
#else
	public static string resRoot = "https://solitaireconfig.s3.amazonaws.com";
#endif

	public static string DataPath
	{
		get
		{
			if (develop)
				return Application.streamingAssetsPath;

			if (isLocal)
				return resRoot;
			else
				return Application.persistentDataPath;
		}
	}
	static public bool isLocal { get { return (!resRoot.StartsWith("http://")); } }


    static public bool lowLevel { get; private set; }

    public static void Init()
	{
        char[] arrChar = new char[1000 * 1000];
        arrChar[1000 * 1000 - 1] = 'a';
        lowLevel = SystemInfo.systemMemorySize < 700;
		Debug.Log("SystemInfo.systemMemorySize: " + SystemInfo.systemMemorySize);
        CanvasHight = GameObject.Find("UIRoot").GetComponent<RectTransform>().rect.height;
        IsDoubleLongScreen = CanvasHight / CanvasWidth >= 2;
		Camera.main.orthographicSize = CanvasHight/2;
	}
}