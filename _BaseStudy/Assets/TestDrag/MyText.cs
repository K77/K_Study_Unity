using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyText : Text
{
    public override void Rebuild(CanvasUpdate update)
    {
//        if (this.transform.position.y>0)
//        {
//            base.Rebuild(update);
//        }
    }

    public override void SetVerticesDirty()
    {
        if (this.transform.position.y>0)
        base.SetVerticesDirty();
    }

    public override void SetLayoutDirty()
    {
        if (this.transform.position.y>0)

        base.SetLayoutDirty();
    }

    private void Update()
    {
        Debug.Log(this.transform.position.y);
    }

//    public override void LayoutComplete()
//    {
////        base.LayoutComplete();
//    }

//    protected override void OnPopulateMesh(VertexHelper toFill)
//    {
////        if (this.transform.position.y>0)
////        base.OnPopulateMesh(toFill);
//    }
}
