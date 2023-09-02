using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestMelt : MonoBehaviour
{
    private static readonly int BallTransforms = Shader.PropertyToID("_BallTransforms");
    static System.Random RND = new System.Random();
    public RawImage rawImage;
    Material _material;
    int ballSize = 20;
    private Vector4[] _ballsForDraw;
    
    private List<Vector4> add = new List<Vector4>();
    float moveStep = 0.01f;
    // Start is called before the first frame update
    void Start()
    {
        _material = rawImage.material;
        _ballsForDraw = new Vector4[ballSize];
        for (int i=0;i<_ballsForDraw.Length;i++)
        {
            _ballsForDraw[i].x = ((float)RND.NextDouble())*4+3;
        }
        
        add.Add(new Vector4(0,moveStep,moveStep));
        add.Add(new Vector4(0,-moveStep,moveStep));
        add.Add(new Vector4(0,moveStep,-moveStep));
        add.Add(new Vector4(0,-moveStep,-moveStep));
    }

    private bool enableUpdate = true;
    // Update is called once per frame
    void Update()
    {
        if (!enableUpdate) return;

        for (int i=0;i<_ballsForDraw.Length;i++)
        {
            _ballsForDraw[i] += add[RND.Next(4)];
        }
        _material.SetVectorArray(BallTransforms, _ballsForDraw);
    }

    private void OnGUI()
    {
        if (GUI.Button(new Rect(200,200,200,200), ""))
        {
            enableUpdate = !enableUpdate;
        }
    }
}
