//当你“yield”一个方法时，你相当于说了，“现在停止这个方法，然后在下一帧中从这里的下一行（下一步）重新开始！”。
//yield return的作用是在执行到这行代码之后，将控制权立即交还给外部。yield return之后的代码会在外部代码再次调用MoveNext时才会执行
using UnityEngine;
using System.Collections;

public class TestIEnumerator : MonoBehaviour {

	// Use this for initialization
	void Start () {
		Debug.Log (int.MaxValue);
//		StartCoroutine (countDown());
		StartCoroutine (SaySomeThings());
	}
	IEnumerator countDown(){
		for(float timer = 3; timer >= 0; timer -= Time.deltaTime)  
			yield return 0;  

		Debug.Log("This message appears after 3 seconds!");  
	}

	IEnumerator SaySomeThings()  
	{  
		Debug.Log ("SaySomeThings, frame: " + frame);
		Debug.Log("The routine has started");  
		yield return StartCoroutine(Wait(1.0f));  
		Debug.Log("1 second has passed since the last message");  
		yield return StartCoroutine(Wait(2.5f));  
		Debug.Log("2.5 seconds have passed since the last message");  
//		yield return StartCoroutine (new SubIEnumerator1 ());
//		Debug.Log("SubIEnumerator1 done!!!");
	}  

	//Our wait function  
	IEnumerator Wait(float duration)  
	{  
		Debug.Log ("Wait, frame: " + frame);
		for(float timer = 0; timer < duration; timer += Time.deltaTime)  
			yield return 0;  
	}  
	int frame = 0;
	// Update is called once per frame
	void Update () {
		frame++;
	}
}
