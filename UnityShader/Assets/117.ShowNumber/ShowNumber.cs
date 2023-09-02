using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

public class ShowNumber : MonoBehaviour
{
    public RawImage rawImage;

    public Material material;
    private int row = 16;//column
    // Start is called before the first frame update
    void Start()
    {
        material = rawImage.material;
        material.SetFloat("_Row",row);
        Color[] arrColorZero = new Color[row * row]; //默认值都是0//todo 需要优化
        var texture = new Texture2D(row, row, TextureFormat.Alpha8, false)
            {filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp}; //hsv 24=8位*3
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < row; j++)
            {
                arrColorZero[i*row+j] = new Color(0,0,0,(i*row+j)%100/255f);
            }
        }
        texture.SetPixels(arrColorZero);
        texture.Apply();
        rawImage.texture = texture;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
