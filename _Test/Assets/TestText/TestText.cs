using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TestText : MonoBehaviour,IDragHandler
{
	public GameObject can0;
	public GameObject can1;
	public GameObject can2;
	public GameObject can3;

	public GameObject txt;

	// Use this for initialization
	void Start () {
		for (int i = 0; i < 40; i++)
		{
			for (int j = 0; j < 40; j++)
			{
				var txtTemp = GameObject.Instantiate(txt, getCanTrans(i/10));
				(txtTemp.transform as RectTransform).anchoredPosition = new Vector2(i*25,j*25);
			}
		}
		txt.SetActive(false);
	}

	Transform getCanTrans(int ind = 0)
	{
		if (ind == 1) return can1.transform;
		if (ind == 2) return can2.transform;
		if (ind == 3) return can3.transform;
		return can0.transform;
	}
	
	
	public void OnDrag(PointerEventData eventData)
	{
		(this.transform as RectTransform).anchoredPosition += eventData.delta;
	}
}

