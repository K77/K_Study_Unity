using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using XLua;

public class MgrLuaLoader : SingleMono<MgrLuaLoader>
{
    public override void Init(Action initComplete = null)
    {
        base.Init(initComplete);
        Main.luaenv.AddLoader((ref string filename) =>
        {
            string fullPath = Application.persistentDataPath + "/Lua/"+filename+".lua";
            if (!File.Exists(fullPath))
            {
                return null;
            }
            return File.ReadAllBytes(fullPath);
        });
        base.InitDone();
    }
}

// public class LuaLoaderPersist : LuaEnv.CustomLoader
// {
//     
// }
