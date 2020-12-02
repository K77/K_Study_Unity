//SkinnedMesh中Mesh是作为皮肤使用，蒙在骨骼之上的。为了让普通的Mesh具有蒙皮的功能，必须添加蒙皮信息，即Skininfo。
using UnityEngine;
using System.Collections;

public class SubIEnumerator1 : SubIEnumerator {
	public override bool Update ()
	{
		Debug.Log ("SubIEnumerator1 Update called!!!");
		return true;
	}
	public override bool IsDone ()
	{
		Debug.Log ("SubIEnumerator1 IsDone called!!!");
		return false;
	}
}
