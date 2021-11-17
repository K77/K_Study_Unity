using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QueueMgr : SingleMono<QueueMgr>
{
	List<SingleBase> mgrs = new List<SingleBase>();
	public void addMember(SingleBase singleton)
	{
		mgrs.Add(singleton);
	}
	bool begined = false;
	public void begin(System.Action action = null)	{
		initComplete = action;
		inited = false;
		begined = true;
	}

	void Update () {
		if (inited || !begined)
			return;
		if (mgrs.Count == 0)
		{
			inited = true;
            StartCoroutine(done());
			return;
		}
		//Debug.Log("cur init mgr: "+mgrs[0].GetType());
		if (mgrs[0].inited)
		{
			mgrs.RemoveAt(0);
		}
		else if (!mgrs[0].initing)
			mgrs[0].Init();
	}
    IEnumerator done() {
        yield return null;
		begined = false;
		inited = true;
		if (initComplete != null)
		{
			initComplete();
			initComplete = null;
		}
    }
}