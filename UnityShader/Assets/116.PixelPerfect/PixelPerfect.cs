using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PixelPerfect : MonoBehaviour
{
    public Image image;

    private Material material;

    public InputField texInput;
    // Start is called before the first frame update
    void Start()
    {
        material = image.material;
    }

    // Update is called once per frame
    void Update()
    {
        material.SetFloat("_Temp",float.Parse(texInput.text));
    }
}
