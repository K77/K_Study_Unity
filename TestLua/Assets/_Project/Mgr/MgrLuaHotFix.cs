using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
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
        // var path = Application.streamingAssetsPath+"/abc/LuaList1.txt";
        if (Application.platform != RuntimePlatform.Android)
        {
            path = "file://" + path;
        }
        Debug.Log("LUA: path: "+path);
        WWW www =new WWW(path);

        yield return www;

        if(www.isDone)
        {
            Debug.Log("LUA: www.bytes.Length: "+www.bytes.Length);
            StartCoroutine(CopyAllFiles(www.text));
        }
        yield return null;
    }

    IEnumerator CopyAllFiles(string filePaths)
    {
        string[] paths = filePaths.Split('\n');
        List<string> list = new List<string>(paths);
        Debug.Log("Application.persistentDataPath: "+Application.persistentDataPath);
        
        // if (!Directory.Exists(Application.persistentDataPath+"/"+"Lua"))
        // {
        //     Directory.CreateDirectory(Application.persistentDataPath + "/" + "Lua");
        // }
        foreach (var var in paths)
        {
            if (string.IsNullOrEmpty(var))
            {
                continue;
            }
            string pathSource = Application.streamingAssetsPath + var;
            

            // foreach (var VARIABLE in directory.Directory)
            // {
            //     if (!Directory.Exists(VARIABLE.ToString()))
            //     {
            //         
            //     }
            // }
            if (Application.platform != RuntimePlatform.Android)
            {
                pathSource = "file://" + pathSource;
            }
            Debug.Log("LUA: www.path "+pathSource);
            WWW www =new WWW(pathSource);

            yield return www;

            if(www.isDone){
                string pathTarget = Application.persistentDataPath+ "/" + var;
                FileInfo directory = new FileInfo(pathTarget);
                if (!directory.Directory.Exists)
                {
                    Directory.CreateDirectory(directory.Directory.FullName);
                }
                
                // FileStream fs = new FileStream(pathTarget, FileMode.Create, FileAccess.Write);
                // BinaryWriter bw = new BinaryWriter(fs);
                // bw.Write(www.bytes);
                // bw.Close();
                // fs.Close();

                File.WriteAllBytes(pathTarget, www.bytes);// todo
                list.Remove(var);
                if (list.Count == 0)
                {
                    InitDone();
                }
            }
        }
    }
}