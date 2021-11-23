using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;
using XLua;

public class Main : MonoBehaviour
{
    static public LuaEnv luaenv = null;
    private LuaBehav luaMain;
    
    [CSharpCallLua]
    public interface LuaBehav
    {
        void Init();
        void Update();
    }
    
    // Start is called before the first frame update
    void Start()
    {
        luaenv = new LuaEnv();
        // luaenv.DoString("print('hello world from C#')");
        Application.targetFrameRate = 120;
#if !UNITY_EDITOR
        QueueMgr.instance.addMember(MgrLuaHotFix.instance);
#endif
        
        QueueMgr.instance.addMember(MgrLuaLoader.instance);
        
        QueueMgr.instance.begin(delegate ()
        {
            System.GC.Collect();
            Application.targetFrameRate = 60;
            luaenv.DoString("require 'main'");
            luaMain = luaenv.Global.Get<LuaBehav>("LuaMain");
            luaMain.Init();
        });
    }


    private void Update()
    {
        if (luaMain!=null)
        {
            luaMain.Update();
        }
    }
    // IEnumerator initComplete()
    // {
    //     System.GC.Collect();
    //     yield return null;
    // }
}