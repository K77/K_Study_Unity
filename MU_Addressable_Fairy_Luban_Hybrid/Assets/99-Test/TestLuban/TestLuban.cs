using System.Collections;
using System.Collections.Generic;
using cfg;
using Luban;
using UnityEngine;

public class TestLuban : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var tables = new Tables(loadTable);
        Debug.Log("tables.Tbitem[1001].Name:"+tables.Tbitem[1001].Name);
        // tables.Tbitem[1001].Name
    }

    private ByteBuf loadTable(string name)
    {
        var bytes = Resources.Load<TextAsset>(name);
        return new ByteBuf(bytes.bytes);
        // return null;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
