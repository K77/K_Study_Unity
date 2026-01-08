using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NativeMgr
{
	public static void DoVibrator()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaClass pluginClass = new AndroidJavaClass("wonder.city.unity.wkandroid.AndroidPluginUtil");
        if (pluginClass == null)
        {
            return;
        }
        pluginClass.CallStatic("setVibrator");
#endif
#if UNITY_IOS && !UNITY_EDITOR
        setVibratorIOS();
#endif
	}

	// Update is called once per frame
	public static void DoLog(string str)
	{
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaClass pluginClass = new AndroidJavaClass("wonder.city.unity.wkandroid.AndroidPluginUtil");
        if (pluginClass == null)
        {
            return;
        }
        pluginClass.CallStatic("setVibrator");
#endif
#if UNITY_IOS && !UNITY_EDITOR
        setVibratorIOS();
#endif
	}
}
