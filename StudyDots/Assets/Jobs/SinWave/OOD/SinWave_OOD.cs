using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SinWave_OOD : MonoBehaviour
{
    [SerializeField] private Transform tmp;
    [Range(10, 100)] public int xHalfCount = 40;
    [Range(10, 100)] public int zHalfCount = 40;
    private List<Transform> cubesList;
    // Start is called before the first frame update
    void Start()
    {
        cubesList = new List<Transform>();
        for (int i = -xHalfCount; i < xHalfCount; i++)
        {
            for (int j = -zHalfCount; j < zHalfCount; j++)
            {
                var cube = Instantiate(tmp);
                cube.position = new Vector3(i * 1.1f, 0, j * 1.1f);
                cubesList.Add(cube.transform);
            }
        }
        tmp.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        for (var i = 0; i < cubesList.Count; i++)
        {
            var distance = Vector3.Distance(cubesList[i].position, Vector3.zero);
            cubesList[i].localPosition += Vector3.up * Mathf.Sin(Time.time * 3f + distance * 0.2f);
        }
    }
}
