--[[
   Created by Quanquan.L
   Date: 2020-06-18
   Time: 16:51
   Des:
        Lua中游戏循环的主入口，从LuaUpdater.cs 调过来的
--]]

GameUpdate = 
{
    m_updateList = {}
}
-- 注册Update回调，ins参数必须为继承自BaseClass的类实例化出来的对象，不能为全局表
function GameUpdate.AddUpdate(ins, func)
    if ins.__ctype == ClassType.instance then
        local uuid = ins.__uuid
        if GameUpdate.m_updateList[uuid] == nil then
            GameUpdate.m_updateList[uuid] = {}
            GameUpdate.m_updateList[uuid].ins = ins
            GameUpdate.m_updateList[uuid].func = {}
            table.insert(GameUpdate.m_updateList[uuid].func, func)

        else
            table.insert(GameUpdate.m_updateList[uuid].func, func)
        end
    end
end
-- 移除Update回调
function GameUpdate.RemoveUpdate(ins, func)
    if ins.__ctype == ClassType.instance then
        local uuid = ins.__uuid
        if GameUpdate.m_updateList[uuid] ~= nil then
            for k,v in pairs(GameUpdate.m_updateList[uuid].func) do
                if v == func then
                    table.remove(GameUpdate.m_updateList[uuid].func, k)
                    break
                end
            end
            if IsTableEmpty(GameUpdate.m_updateList[uuid].func) then
                GameUpdate.m_updateList[uuid] = nil
            end
        end
    end
end

-- 对应MonoBehaviour的Update
-- deltaTime -> Time.deltaTime
-- unscaledDeltaTime -> Time.unscaledDeltaTime
function Update(deltaTime, unscaledDeltaTime)
    for i, v in pairs(GameUpdate.m_updateList) do
        if v.ins ~= nil then
            for j,f in pairs(v.func) do
                f(v.ins, deltaTime, unscaledDeltaTime)
            end
        end
    end
end

-- 对应MonoBehaviour的LateUpdate
function LateUpdate()
    
end

-- 对应MonoBehaviour的FixedUpdate
function FixedUpdate()
    
end