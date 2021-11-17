using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MgrLuaHotFix : SingleMono<MgrLuaHotFix>
{
    public static string PathListFile = "LuaList.txt";

    public override void Init(Action initComplete = null)
    {
        base.Init(initComplete);
        StartCoroutine(DownList());
    }

    IEnumerator DownList()
    {
        var path = Application.streamingAssetsPath+"/"+ PathListFile;
        if (Application.platform != RuntimePlatform.Android)
        {
            path = "file:///" + path;
        }
        WWW www =new WWW(path);

        yield return www;

        if(www.isDone)
        {
            StartCoroutine(CopyAllFiles(www.text));
        }
        yield return null;
    }

    IEnumerator CopyAllFiles(string filePaths)
    {
        string[] paths = filePaths.Split('\n');
        List<string> list = new List<string>(paths);
        Debug.Log("Application.persistentDataPath: "+Application.persistentDataPath);
        if (!Directory.Exists(Application.persistentDataPath+"/"+"Lua"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/" + "Lua");
        }
        foreach (var var in paths)
        {
            if (string.IsNullOrEmpty(var))
            {
                continue;
            }
            string pathTmp = Application.streamingAssetsPath + var;
            if (Application.platform != RuntimePlatform.Android)
            {
                pathTmp = "file:///" + pathTmp;
            }
            WWW www =new WWW(pathTmp);

            yield return www;

            if(www.isDone){

                //拷贝数据库到指定路径
                string path = Application.persistentDataPath+ "/" + var;
                File.WriteAllBytes(path, www.bytes);
                list.Remove(var);
                if (list.Count == 0)
                {
                    InitDone();
                }
            }

        }
    }
}