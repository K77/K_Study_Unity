using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestMesh : MonoBehaviour
{
	public GameObject cube;//24个顶点
    // Start is called before the first frame update
    void Start()
    {
		var mf =cube.GetComponent<MeshFilter>();
		var vect = mf.mesh.vertices;
		var tris = mf.mesh.triangles;
		Debug.Log("~~~~~~~~~~~~~");
	}

    // Update is called once per frame
    void Update()
    {
        
    }
}
