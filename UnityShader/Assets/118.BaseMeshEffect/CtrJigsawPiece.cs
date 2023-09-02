using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CtrJigsawPiece : BaseMeshEffect
{
    public void Init()
    {
        
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int posT = 0;

    public int posP = 0;
//    private int _pos = 0;
//    //templete
//    public void setPosT(int posx,int posy)
//    {
//        _pos = pos;
//        if (_pos>=16) _pos = 15;
//        if (_pos<0) _pos = 0;
//    }
//    //paint
//    public void setPosP(int posx,int posy)
//    {
//        _pos = pos;
//        if (_pos>=16) _pos = 15;
//        if (_pos<0) _pos = 0;
//    }
    public override void ModifyMesh(VertexHelper vh)
    {
        Debug.Log(vh.currentVertCount);
        UIVertex vert = new UIVertex();
        for (int i = 0; i < vh.currentVertCount; i++) {
            vh.PopulateUIVertex(ref vert, i);
            vert.uv1 = new Vector2(posP, posT);          
            vh.SetUIVertex(vert, i);
        }
    }
}
