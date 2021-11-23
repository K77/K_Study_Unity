function LoadRes(url,callback)
    res = CS.UnityEngine.Resources.Load(url)
    callback(res)
end

function FindObj(url) 
    obj = CS.LuaAdapter.FindObj(url)
    return obj
end

---LoadObj
---@param url table
---@param root table
function LoadObj(url,root)
    obj = CS.LuaAdapter.LoadObj(url,root)
    return obj
end
