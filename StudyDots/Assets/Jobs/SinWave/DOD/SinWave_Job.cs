using System.Collections;
using System.Collections.Generic;
// using System.ComponentModel;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

public class SinWave_Job: MonoBehaviour
{
    [BurstCompile]
    struct WaveCubeJob:IJobParallelForTransform
    {
        [ReadOnly] public float deltaTime;

        public void Execute(int index, TransformAccess transform)
        {
            var distance = Vector3.Distance(transform.position, Vector3.zero);
            transform.localPosition += Vector3.up * math.sin(deltaTime * 3f + distance * 0.2f);
        }
    }
    
    
    [SerializeField] private Transform tmp;
    [Range(10, 100)] public int xHalfCount = 40;
    [Range(10, 100)] public int zHalfCount = 40;
    // private List<Transform> cubesList;
    private TransformAccessArray _transformAccessArray;
    // Start is called before the first frame update
    void Start()
    {
        _transformAccessArray = new TransformAccessArray(4*xHalfCount*zHalfCount);
        // cubesList = new List<Transform>();
        for (int i = -xHalfCount; i < xHalfCount; i++)
        {
            for (int j = -zHalfCount; j < zHalfCount; j++)
            {
                var cube = Instantiate(tmp);
                cube.position = new Vector3(i * 1.1f, 0, j * 1.1f);
                _transformAccessArray.Add(cube.transform);
            }
        }
        tmp.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // for (var i = 0; i < cubesList.Count; i++)
        // {
        //     var distance = Vector3.Distance(cubesList[i].position, Vector3.zero);
        //     cubesList[i].localPosition += Vector3.up * Mathf.Sin(Time.time * 3f + distance * 0.2f);
        // }
        var waveCubeJob = new WaveCubeJob()
        {
            deltaTime = Time.deltaTime
        };
        var waveCubeJobHandle = waveCubeJob.Schedule(_transformAccessArray);
        waveCubeJobHandle.Complete();
    }
}