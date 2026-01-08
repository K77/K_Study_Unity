using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class TodayRecommendTagMeta
{
    public List<TodayRecommendTagItemMeta> tag_list;
    public string strategy;
}
public class TodayRecommendTagItemMeta
{
    public List<string> pic_list;
    public string icon;
    public string name;
}