using UnityEngine;
using System.Collections;
using System.Security.Cryptography;
using System;

public class TestRandom : MonoBehaviour {

	// Use this for initialization
	void Start () {
		byte[] randomBytes = new byte[4];  
		RNGCryptoServiceProvider rngCrypto =  
			new RNGCryptoServiceProvider();  
		rngCrypto.GetBytes(randomBytes);  
		uint rngNum = BitConverter.ToUInt32(randomBytes, 0);//此为随机数  
		Debug.Log(rngNum);
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
