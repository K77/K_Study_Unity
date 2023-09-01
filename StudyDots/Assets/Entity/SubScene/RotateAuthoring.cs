using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

struct RotateSpeed : IComponentData
{
    public float rotateSpeed;
}

public class RotateAuthoring : MonoBehaviour
{
    [Range(0, 360)] public float rotateSpeed = 360f;
    public class Baker:Baker<RotateAuthoring>
    {
        public override void Bake(RotateAuthoring authoring)
        {
            var data = new RotateSpeed
            {
                rotateSpeed = math.radians(authoring.rotateSpeed)
            };
            AddComponent(data);
        }
    }
}
