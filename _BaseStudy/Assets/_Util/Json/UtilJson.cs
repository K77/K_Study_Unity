using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UtilJson
{
    public static T GetData<T>(string text) where T : class
    { 
        //JsonData table = AnalysisJson.Analy<JsonData>(text); 
        //T t = JsonMapper.ToObject<T>(table.ToJson()); 
        // T t = JsonConvert.DeserializeObject<T>(text); 
        T t = JsonUtility.FromJson<T>(text);
        return t;
    }
}