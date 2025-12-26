using System;
using System.Collections.Generic;
using UnityEngine;

public class MgrMonstor : MonoBehaviour
{
    [SerializeField]
    private SMMonstor mons;


    private List<SMMonstor> listMons = new List<SMMonstor>();
    private void Start()
    {
        listMons.Add(mons);
        SMMonstor tmp;
        for (int i = 0; i < _Conf0.CountMons-1; i++)
        {
            tmp = GameObject.Instantiate(mons,mons.transform.parent);
            
            listMons.Add(tmp);
        }
        foreach (var monstor in listMons)
        {
            monstor.Init();
            monstor.Reborn();
        }
    }

    private float intervalUpdate = 1f;
    private float tmpUpdate = 0;
    private void Update()
    {
        tmpUpdate += Time.deltaTime;
        if (tmpUpdate>intervalUpdate)
        {
            tmpUpdate -= intervalUpdate;
            foreach (var monstor in listMons)
            {
                
            }
        }
        // throw new NotImplementedException();
    }
}
