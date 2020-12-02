using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class CtrMap:SingleMono<CtrMap>
{
	InfoMap infoMap = null;
	List<InfoMapObj> listInfoObj = new List<InfoMapObj>();
	KStar kStar;
	GameObject mapRoot;
	public override void Init(Action initComplete = null)
	{
		ConfMapObj.Init();
		base.Init(initComplete);
		mapRoot = GameObject.Find("MapRoot");
	}
	public override SingleBase Dispose()
	{
		foreach (var infoObj in listInfoObj)
		{
			GameObject.DestroyImmediate(infoObj.obj);
		}
		listInfoObj.Clear();
		return base.Dispose();
	}
	public string CurMapId { private set; get; }
	public InfoMap CurMap;

	List<string> listRes = new List<string>();
	public void LoadMap(string id,Action loadComplete)
	{
		Dispose();
		infoMap = new InfoMap(id);
		listRes.Clear();

        //MgrRes.instance.loadFromResource("MapObj/" + id, delegate (UnityEngine.Object obj)
        //{
        //    GameObject ground = GameObject.Instantiate(obj as GameObject, mapRoot.transform);
        //    gameObject.transform.localPosition = Vector3.zero;
        //    gameObject.transform.eulerAngles = Vector3.zero;
        //});
        foreach (var info in infoMap.listMapObj)
		{
			MgrRes.instance.loadFromResource("MapObj/"+info.url, delegate (UnityEngine.Object obj)
			{
				//todo by k //generate grid//init gameObj//camera pos
				GameObject gameObject = GameObject.Instantiate(obj as GameObject, mapRoot.transform);
				gameObject.transform.localPosition = new Vector3(info.pos.x,0, info.pos.y);
				gameObject.transform.localRotation = UnityEngine.Quaternion.AngleAxis(90*info.quadrant,Vector3.down);
				listRes.Add(info.url);
				if (listRes.Count == infoMap.listMapObj.Count && loadComplete!=null)
					loadComplete();
			});
		}
		kStar = new KStar(infoMap.grid);
	}
	public List<PairInt> findPath(PairInt nStart, PairInt nEnd)
	{
		return kStar.findPath(nStart, nEnd);
	}
}