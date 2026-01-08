using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Object = UnityEngine.Object;
using UnityEngine.UI;
using Spine.Unity;

public static class ImageEnhance
{
    static public void setAlpha(this Image img, float alpha)
    {
        if (img != null && alpha >= 0f && alpha <= 1f)
        {
            var tempColor = img.color;
            tempColor.a = alpha;
            img.color = tempColor;
        }
        else
        {
            Debug.LogError("null image or wrong alpha value");
        }
    }

    static public void setUrl(this Image img, string url)
    {
        MgrRes.instance.loadFromResource<Sprite>(url, delegate (Object obj)
        {
            Sprite texture = obj as Sprite;
            if (img != null && texture != null)
                img.sprite = texture;
            else
                Debug.LogError("file load err: " + url);
        });
    }
    //static public void setUrl(this Sprite img, string url)
    //{
    //    MgrRes.instance.loadFromResource(url, delegate (Object obj)
    //    {
    //        if (img != null)
    //            img = obj as Sprite;
    //    });
    //}
}
public static class SkeletonGraphicEnhance
{
    static public void setUrl(this SkeletonGraphic stg, string url)
    {
        MgrRes.instance.loadFromResource<SkeletonDataAsset>(url, delegate (Object obj)
        {
            SkeletonDataAsset sda = obj as SkeletonDataAsset;
            if (stg != null && sda != null)
                stg.skeletonDataAsset = sda;
            else
                Debug.LogError("file load err: " + url);
        });
    }
    static public void setUrlMaterial(this SkeletonGraphic stg, string url)
    {
        MgrRes.instance.loadFromResource<Material>(url, delegate (Object obj)
        {
            Material sda = obj as Material;
            if (stg != null && sda != null)
                stg.material = sda;
            else
                Debug.LogError("file load err: " + url);
        });
    }
}
public static class _Renderer
{
    static public void setUrl(this Renderer render, string url)
    {
        MgrRes.instance.loadFromResource<Material>(url, delegate (Object obj)
        {
            Material sda = obj as Material;
            if (render != null && sda != null)
                render.material = sda;
            else
                Debug.LogError("file load err: " + url);
        });
    }
}
public class MgrRes : SingleMono<MgrRes>
{
    Dictionary<string, List<Action<Object>>> dicLoading = new Dictionary<string, List<Action<Object>>>();
    Dictionary<string, Object> dicCache = new Dictionary<string, Object>();

	public GameObject loadFromResourceSSSS(string url) {
		Object obj = Resources.Load(url);
		return obj as GameObject;
	}

    public void loadFromResource(string url, Action<Object> loadComplete) {
        loadFromResource<Object>(url, loadComplete);
    }
    public void loadFromResource<T>(string url, Action<Object> loadComplete) where T : UnityEngine.Object
    {
        if (dicCache.ContainsKey(url))
        {
            loadComplete(dicCache.TryGet(url, null));
            return;
        }

        if (dicLoading.ContainsKey(url))
        {
            List<Action<Object>> actions = dicLoading.TryGet(url, null);
            actions.Add(loadComplete);
        }
        else
        {
            dicLoading.TryAdd(url, new List<Action<Object>> { loadComplete });
            StartCoroutine(Load<T>(url));
        }
    }

    IEnumerator Load<T>(string url) where T : UnityEngine.Object
    {
        ResourceRequest rr = Resources.LoadAsync<T>(url);
        yield return rr;
        List<Action<Object>> backs = dicLoading.TryGet(url, null);
        if (backs != null)
            foreach (var back in backs) { back(rr.asset as T); }
        dicLoading.Remove(url);
    }
}