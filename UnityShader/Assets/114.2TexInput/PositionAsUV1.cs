using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
 
[AddComponentMenu("UI/Effects/Position As UV1", 16)]
public class PositionAsUV1 : BaseMeshEffect {
 
 
    [SerializeField]
    RectTransform m_maskImageRectTr;
    [SerializeField]
    RectTransform m_imageRectTr;
    
    Vector4 vec;
    
    [SerializeField]
    int m_rowIdx;
    [SerializeField]
    int m_colIdx;
    [SerializeField]
    Vector2 m_margin;
 
    // Use this for initialization
    protected override void Start() {
        base.Start();
        Vector2 vv = m_imageRectTr.sizeDelta/(m_maskImageRectTr.sizeDelta);
        vec.x = ((m_colIdx - 1) * (m_margin.x + m_imageRectTr.sizeDelta.x) + m_imageRectTr.sizeDelta.x) / m_maskImageRectTr.sizeDelta.x;
        vec.y = ((m_rowIdx - 1) * (m_margin.y + m_imageRectTr.sizeDelta.y) + m_imageRectTr.sizeDelta.y) / m_maskImageRectTr.sizeDelta.y;
        vec.z = vv.x;
        vec.w = vv.y;
    }
    public void SetRowCol(int _row,int _col) {
        m_rowIdx = _row;
        m_colIdx = _col;
    }
    protected PositionAsUV1() { }
//    public override void ModifyMesh(Mesh mesh)
//    {
//        if (!IsActive())
//            return;
//
//        var verts = mesh.vertices.ToList();
//        var uvs = ListPool<Vector2>.Get();
//
//        for (int i = 0; i < verts.Count; i++)
//        {
//            var vert = verts[i];
//            uvs.Add(new Vector2(verts[i].x, verts[i].y));
//            verts[i] = vert;
//        }
//        mesh.SetUVs(1, uvs);
//        ListPool<Vector2>.Release(uvs);
//    }
    public override void ModifyMesh(VertexHelper vh) {
        UIVertex vert = new UIVertex();
        for (int i = 0; i < vh.currentVertCount; i++) {
            vh.PopulateUIVertex(ref vert, i);
            vert.uv1 = new Vector2(vec.x, vec.y);
            vert.uv2 = new Vector2(vec.z, vec.w);          
            vh.SetUIVertex(vert, i);
        }
    }
}