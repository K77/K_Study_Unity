using UnityEngine;
using XLua;

[LuaCallCSharp]
public class LuaAdapter
{
    public static void SetObjPos(GameObject obj, float posx, float posy, float posz)
    {
        obj.transform.position = new Vector3(posx, posy, posz);
    }

    public static void SetObjParent(GameObject obj,GameObject p)
    {
        obj.SetParent(p);
    }
    
    public static GameObject FindObj(string url)
    {
        Debug.Log("C#: FindObj");
        return GameObject.Find(url);
    }
    
    public static GameObject LoadObj(string url,GameObject root)
    {
        Debug.Log("C#: LoadObj");
        var obj = GameObject.Instantiate(Resources.Load(url),root?.transform) as GameObject;
        return obj;
    }
}