using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public struct TestStruct{
	public int age;
	int sex;
	int grade;
	int a;
	int b;
	float c;
	float x;
	float y;
	float z;
}
public class TestSysStack : MonoBehaviour {
	TestStruct[] _arrStruct;
	// Use this for initialization
	void Start () {
		TestStruct[] arrStruct = new TestStruct[10000000];
		_arrStruct = arrStruct;
	}
	int i = 0;
	// Update is called once per frame
	void Update () {
		Debug.Log (_arrStruct [i].age);
		i++;
		if(i>=_arrStruct.Length)
			i=0;
	}
}
