//处理配置文件，我们需要一个 all string in config, 其中的所有字符串都存在一个stringbuilder之中
using UnityEngine;
using System.Collections;
using System.Text;

public class TestString : MonoBehaviour {

	// Use this for initialization
	void Start () {
		StringBuilder test = new StringBuilder("I was 你好in the test this string", 40);
		Debug.Log(test.ToString (0,8));
	}
	
	// Update is called once per frame
	void Update () {
		
		
	}
}
