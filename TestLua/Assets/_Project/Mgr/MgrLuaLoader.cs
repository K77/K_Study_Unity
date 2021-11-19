using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using XLua;

public class MgrLuaLoader : SingleMono<MgrLuaLoader>
{
    public override void Init(Action initComplete = null)
    {
        base.Init(initComplete);
#if UNITY_EDITOR
        Main.luaenv.AddLoader((ref string filename) =>
        {
            string fullPath = Application.streamingAssetsPath + "/Lua/"+filename+".txt";
            if (!File.Exists(fullPath))
            {
                fullPath = Application.streamingAssetsPath + "/Lua/"+filename+".lua";
            }
            
            if (!File.Exists(fullPath))
            {
                return null;
            }

            // FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            // BinaryReader br = new BinaryReader(fs);
            // var tmp = br.ReadBytes((int) fs.Length);
            // fs.Close();
            // br.Close();
            // return tmp;
            
            var bytes = File.ReadAllBytes(fullPath);
            return bytes;
        });
#else
        Main.luaenv.AddLoader((ref string filename) =>
        {
            string fullPath = Application.persistentDataPath + "/Lua/"+filename+".txt";
            if (!File.Exists(fullPath))
            {
                fullPath = Application.persistentDataPath + "/Lua/"+filename+".lua";
            }
            
            if (!File.Exists(fullPath))
            {
                return null;
            }

            // FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            // BinaryReader br = new BinaryReader(fs);
            // var tmp = br.ReadBytes((int) fs.Length);
            // fs.Close();
            // br.Close();
            // return tmp;
            
            var bytes = File.ReadAllBytes(fullPath);
            return bytes;
        });
#endif
        base.InitDone();
    }
}
