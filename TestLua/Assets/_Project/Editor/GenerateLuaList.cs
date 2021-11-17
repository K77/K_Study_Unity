using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public class GenerateLuaList : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [MenuItem("XLua/Generate LuaList", false, 1)]
    public static void GenList()
    {
        string path = Path.Combine(Application.streamingAssetsPath, MgrLuaHotFix.PathListFile);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
 
        StringBuilder sb = new StringBuilder();


        string[] arrStrAudioPath = Directory.GetFiles(Application.streamingAssetsPath + "/lua/");
        foreach (var VARIABLE in arrStrAudioPath)
        {
            if (VARIABLE.EndsWith(".meta"))
            {
                continue;
            }

            var tmp = VARIABLE.Substring(Application.streamingAssetsPath.Length);
            sb.AppendLine(tmp);
            Debug.Log(tmp);
        }
        
        File.WriteAllText(path, sb.ToString(0,sb.Length-1));
        AssetDatabase.Refresh();
    }
}