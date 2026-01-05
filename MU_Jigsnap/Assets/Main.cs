using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Main : MonoBehaviour
{

    public const int CountRow = 4;

    // [SerializeField]private GameObject btn;
    [SerializeField]private ItemJig jig;

    // [SerializeField]private Text txt;
    // Start is called before the first frame update
    void Start()
    {
        initJigs();
    }

    private void initJigs()
    {
        ItemJig tmp;
        // btn.transform.localScale = Vector3.one * 1f / CountRow;
        for (int i = 0; i < CountRow; i++)
        {
            for (int j = 0; j < CountRow; j++)
            {
                tmp = GameObject.Instantiate(jig,jig.transform.parent);
                tmp.init(j,i);
                // txt.text = (i * CountRow + j)+"";
                // tmp = GameObject.Instantiate(btn,btn.transform.parent);
                // (tmp.transform as RectTransform).anchoredPosition = 
                //     Vector2.right * (j+0.5f) * 960/CountRow + Vector2.up * (i+0.5f) * 960/CountRow; 
            }
        }
        jig.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
