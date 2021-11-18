using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;

public class Main : MonoBehaviour
{
    static public LuaEnv luaenv = null;
    // Start is called before the first frame update
    void Start()
    {
        luaenv = new LuaEnv();
        // luaenv.DoString("print('hello world from C#')");
        Application.targetFrameRate = 120;
        
        QueueMgr.instance.addMember(MgrLuaHotFix.instance);
        QueueMgr.instance.addMember(MgrLuaLoader.instance);
        
        QueueMgr.instance.begin(delegate ()
        {
            System.GC.Collect();
            Application.targetFrameRate = 60;
            luaenv.DoString("require 'Main'");
        });
    }
    // IEnumerator initComplete()
    // {
    //     System.GC.Collect();
    //     yield return null;
    // }
}