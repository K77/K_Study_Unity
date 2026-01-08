using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//如果是远程图片
public class MgrRemoteRes : SingleMono<MgrRemoteRes>
{

	List<string> listDowning = new List<string>();
	public void begenDown()
	{

	}
	//IEnumerator LoadImg()
	//{
	//	WWW www = new WWW(urlImg);
	//	while (!www.isDone)
	//	{
	//		yield return null;
	//	}
	//	RawImage.texture = www.texture;
	//	//Sprite sprite = Sprite.Create(tt, new Rect(0, 0, www.texture.width, www.texture.height), Vector2.zero);
	//}
}
