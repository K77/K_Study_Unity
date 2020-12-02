using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public delegate void GreetingDelegate(string name);

public class TestEvent : MonoBehaviour
{
	// Start is called before the first frame update
	public GreetingDelegate MakeGreet;
	public List<GreetingDelegate> listDelegate = new List<GreetingDelegate>();
	void Start()
    {
		//foreach (var e in MakeGreet)
		//{

		//}
	}

    // Update is called once per frame
    void Update()
    {
        
    }
}
