using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GPU_Instancing : MonoBehaviour
{
    public Image image;
    public Canvas main;
    public GameObject go;
    List<Color> _colors = new List<Color>(){Color.black,Color.blue,Color.green,Color.white,Color.yellow,Color.magenta,Color.gray};
    // Start is called before the first frame update
    void Start()
    {
//        main.GetComponent<Renderer>().GetInstanceID();
//        go.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
//        go.GetComponent<Renderer>().receiveShadows = true;
        
        MaterialPropertyBlock block = new MaterialPropertyBlock();

        for (int i = 0; i < 7; i++)
        {
            var colorID = Shader.PropertyToID("_Color");
            block.SetColor(colorID,_colors[i%_colors.Count]);
            var tmp = GameObject.Instantiate(go);
//            tmp.GetComponent<MeshRenderer>().SetPropertyBlock(block);
            
            tmp.transform.position = go.transform.position + new Vector3((1+i)*1.1f, 0, 0);
            tmp.GetComponent<SpriteRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            tmp.GetComponent<SpriteRenderer>().receiveShadows = false;
            tmp.GetComponent<SpriteRenderer>().sortingOrder = 10;
            tmp.GetComponent<SpriteRenderer>().SetPropertyBlock(block);
        }
//        go.GetComponent<SpriteRenderer>().SetPropertyBlock(block);
//        var ren = image.GetComponent<CanvasRenderer>();
//        image.sprite.getc
        Debug.Log("~~~~~~~~~~~~~~~~~");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}