using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoMap
{
	//GameObject obj;
	public int width { private set; get; }
	public int height { private set; get; }
	public int[,] grid;
	public List<InfoMapObj> listMapObj = new List<InfoMapObj>();
	public InfoMap(string id)
	{
		//LoadMap(id);
		ConfMap._ConfMap conf = ConfMap.LoadMapConf(id);
		width = conf.w;
		height = conf.h;

		foreach (var confTmp in conf.mapObjs)
		{
			var info = InfoMapObj.Create(confTmp.url);
			info.pos = new PairInt(confTmp.pos);
			info.quadrant = confTmp.quadrant;
			listMapObj.Add(info);
		}

		grid = new int[height,width];
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				grid[i, j] = 0;
			}
		}

		foreach (var info in listMapObj)
		{
			for (int i = 0; i < info.h; i++)
			{
				for (int j = 0; j < info.w; j++)
				{
					if (info.quadrant == 0)			grid.add(i + info.pos.y, j + info.pos.x, info.grid[i, j]);
					else if (info.quadrant == 1)	grid.add(info.pos.y+j, info.pos.x-i-1,info.grid[i, j]);
					else if (info.quadrant == 2)	grid.add(info.pos.y-i-1, info.pos.x-j-1,info.grid[i, j]);
					else							grid.add(info.pos.y-j-1, info.pos.x+i, info.grid[i, j]);
				}
			}
		}
		Debug.Log("Map info complete!!!");
	}
}

public class ConfMap
{
    [System.Serializable]
    public class _ConfMap
    {
        public int w;
        public int h;
        public string cameraPos;
        public List<_MapObj> mapObjs;
    }

    [System.Serializable]
    public class _MapObj
    {
        public string url;
        public string pos;
        public int quadrant;
    }

    static Dictionary<string, _ConfMap> dicConf = new Dictionary<string, _ConfMap>();
    public static _ConfMap LoadMapConf(string url)
    {
        if (!dicConf.ContainsKey(url))
        {
            string data = UtilFile.readFile(Application.streamingAssetsPath + "/Map/" + url + ".json");
            _ConfMap _conf = UtilJson.GetData<_ConfMap>(data);
            dicConf.TryAdd(url, _conf);
        }

        return dicConf.TryGet(url, null);
    }
}