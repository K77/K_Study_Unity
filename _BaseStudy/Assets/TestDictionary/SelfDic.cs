using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SelfDic  {
	Dictionary<string,Object> dic = new Dictionary<string, Object>();
	public void setParam(string key,Object obj){
		dic.Add (key, obj);
	}
	public Object getParam(string key){
		Object obj;
		dic.TryGetValue (key, out obj);
		return obj;
	}
}
