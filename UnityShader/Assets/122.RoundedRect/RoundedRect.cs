using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoundedRect : MonoBehaviour
{
    static System.Random RND = new System.Random();
    public RawImage rawImage;
    Material _material;
    private Texture2D _TexData;
    public List<int> listData = new List<int>();
    // Start is called before the first frame update
    void Start()
    {
        _material = rawImage.material;
        float f255 = 1f;
        Texture2D _TexMask = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp};
        _TexMask.SetPixel(0,0,new Color(0f/f255,0f/f255,0,1));
        _TexMask.SetPixel(0,1,new Color(0f/f255,1f/f255,0,1));
        _TexMask.SetPixel(1,0,new Color(1f/f255,0f/f255,0,1));
        _TexMask.SetPixel(1,1,new Color(1f/f255,1f/f255,0,1));
        
//        _TexMask.SetPixel(2,2,new Color(0f/f255,0f/f255,1,1));
//        _TexMask.SetPixel(2,3,new Color(0f/f255,1f/f255,1,1));
//        _TexMask.SetPixel(3,2,new Color(1f/f255,0f/f255,1,1));
//        _TexMask.SetPixel(3,3,new Color(1f/f255,1f/f255,1,1));
//        
//        _TexMask.SetPixel(0,2,new Color(0f/f255,0f/f255,1,1));
//        _TexMask.SetPixel(0,3,new Color(0f/f255,1f/f255,1,1));
//        _TexMask.SetPixel(1,2,new Color(1f/f255,0f/f255,1,1));
//        _TexMask.SetPixel(1,3,new Color(1f/f255,1f/f255,1,1));
//        
//        _TexMask.SetPixel(2,0,new Color(0f/f255,0f/f255,1,1));
//        _TexMask.SetPixel(2,1,new Color(0f/f255,1f/f255,1,1));
//        _TexMask.SetPixel(3,0,new Color(1f/f255,0f/f255,1,1));
//        _TexMask.SetPixel(3,1,new Color(1f/f255,1f/f255,1,1));
        

        _TexMask.Apply(false,false);

        var tmp = _TexMask.GetPixels();        
        _TexData  = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp};
        
        _material.SetTexture("_TexData",_TexData);
        _material.SetTexture("_TexMask",_TexMask);
    }

    private bool enableUpdate = true;
    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                _TexData.SetPixel(i,j,new Color(1,1,1,listData[2*i+j]));
            }
        }

        var tmp = _TexData.GetPixels();
        _TexData.Apply(false,false);
    }

    private void OnGUI()
    {

    }
}
