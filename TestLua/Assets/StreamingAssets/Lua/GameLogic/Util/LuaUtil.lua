--[[
   Created by Quanquan.L
   Date: 2020-07-02
   Time: 10:50
   Des:
       Lua中对应C#Util静态类的静态泛型方法的实例化，避免每次使用时都去实例化一次
       *注意*泛型参数 **必须是引用类型**
       如果是值类型，IL2CPP下不能使用
            静态方法，可以自己写个封装来实例化泛型方法。
            成员方法，可以添加一个扩展方法来实例化泛型方法。该扩展方法使用起来就和普通成员方法一样
--]]


local findFindObject_generic = xlua.get_generic_method(CS.Util, 'FindObject')

local findBtn = findFindObject_generic(CS.UnityEngine.UI.Button)
local findGameObject = findFindObject_generic(CS.UnityEngine.GameObject)
local findImg = findFindObject_generic(CS.UnityEngine.UI.Image)
local findText = findFindObject_generic(CS.UnityEngine.UI.Text)
local findLuaUIText = findFindObject_generic(CS.LuaFramework.LuaUIText)
local findAni = findFindObject_generic(CS.UnityEngine.Animator)
local instantiate_generic = xlua.get_generic_method(CS.UnityEngine.Object, 'Instantiate')
local instantiateGameObject = instantiate_generic(CS.UnityEngine.GameObject)
local CSDictionary_String_Object = CS.System.Collections.Generic.Dictionary(CS.System.String, CS.System.Object)
local findTMProTxt = findFindObject_generic(CS.TMPro.TextMeshProUGUI)
function StringSplit(s, delimiter)
    result = {};
    for match in (s..delimiter):gmatch("(.-)"..delimiter) do
        table.insert(result, match);
    end
    return result;
end

function PrintTable ( t )
    local print_r_cache={}
    local function sub_print_r(t,indent)
        if (print_r_cache[tostring(t)]) then
            print(indent.."*"..tostring(t))
        else
            print_r_cache[tostring(t)]=true
            if (type(t)=="table") then
                for pos,val in pairs(t) do
                    if (type(val)=="table") then
                        print(indent.."["..pos.."] => "..tostring(t).." {")
                        sub_print_r(val,indent..string.rep(" ",string.len(pos)+8))
                        print(indent..string.rep(" ",string.len(pos)+6).."}")
                    elseif (type(val)=="string") then
                        print(indent.."["..pos..'] => "'..val..'"')
                    else
                        print(indent.."["..pos.."] => "..tostring(val))
                    end
                end
            else
                print(indent..tostring(t))
            end
        end
    end
    if (type(t)=="table") then
        print(tostring(t).." {")
        sub_print_r(t,"  ")
        print("}")
    else
        sub_print_r(t,"  ")
    end
    print()
end

local LuaUtil = {
    FindGameObject = findGameObject,
    FindBtn = findBtn,
    FindImg = findImg,
    FindText = findText,
    FindLuaUIText = findLuaUIText,
    FindAni = findAni,
    InstantiateGameObject = instantiateGameObject,
    StringSplit = StringSplit,
    PrintTable = PrintTable,
    CSDictionary_String_Object = CSDictionary_String_Object,
    FindTMProTxt =findTMProTxt,
}

return LuaUtil