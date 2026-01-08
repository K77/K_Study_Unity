using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class InfoMapObj
{
	public GameObject obj;
	public string url;
	public int w;
	public int h;
	public int[,] grid;

	public PairInt pos;
	public int quadrant;//象限 0123
	public static InfoMapObj Create(string url)
	{
		ConfMapObj conf =ConfMapObj.GetMapConf(url);
		if (conf == null)
			return null;
		InfoMapObj info = new InfoMapObj();
		info.url = conf.url;
		info.w = conf.width;
		info.h = conf.height;
		info.grid = conf.grid;
		return info;
	}
}

public class ConfMapObj
{
	[System.Serializable]
	public class _ConfMaps
	{
		public string readme;
		public List<_ConfObj> MapObj;
		//public List<_ConfObj> MapObjs;
	}
	[System.Serializable]
	public class _ConfObj
	{
		public string url;
		public int w;
		public int h;
		public string grid;
	}
	public static _ConfMaps _Conf;//editor模式下需要public
	public static Dictionary<string, ConfMapObj> dicConf = new Dictionary<string, ConfMapObj>();//editor模式下需要public
	public static void Init()
	{
        dicConf = new Dictionary<string, ConfMapObj>();
		string str = UtilFile.readFile(Application.dataPath + "/StreamingAssets/Map/_MapObj.json");
        _Conf = UtilJson.GetData<_ConfMaps>(str);
		foreach (var _conf in _Conf.MapObj)
		{
			ConfMapObj conf = new ConfMapObj();
			conf.width = _conf.w;
			conf.height = _conf.h;
			conf.url = _conf.url;
			conf.grid = new int[conf.height, conf.width];
			int i = 0, j = 0;
            foreach (var s1 in _conf.grid.Split('|'))
            {
                j = 0;
                foreach (var s2 in s1.ToCharArray())
                {
                    int intTmp = s2 - 48;
                    conf.grid[i, j] = intTmp;
                    j++;
                    if (j >= conf.width)
                        break;
                }
                i++;
                if (i >= conf.height)
                    break;
            }
            dicConf.Add(conf.url, conf);
        }
	}
    //----------------------------------------------------------------------------------
    public string url;
	public int width;
	public int height;
	public int[,] grid;

	public static ConfMapObj GetMapConf(string url)
	{
		return dicConf.TryGet(url,null);
	}
}