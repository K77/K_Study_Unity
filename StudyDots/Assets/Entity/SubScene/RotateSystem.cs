using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

// namespace Entity.SubScene
// {
    public partial struct RotateSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }
        
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Debug.Log("asdfasdfasdfasdfasdfds");
            float deltaTime = SystemAPI.Time.DeltaTime;
            foreach (var (transform, speed) in SystemAPI.Query<RefRW<LocalTransform>,RefRO<RotateSpeed>>())
            {
                transform.ValueRW = transform.ValueRO.RotateY(speed.ValueRO.rotateSpeed * deltaTime);
            }
        }
    }
// }