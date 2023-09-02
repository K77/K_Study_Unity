using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeHighLight : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
		GetComponent<MeshRenderer>().material.SetFloat("_HighLight", 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
