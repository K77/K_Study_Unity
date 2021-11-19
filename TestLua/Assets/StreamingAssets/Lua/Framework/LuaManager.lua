--[[
   Created by Quanquan.L
   Date: 2021-09-24
   Time: 16:40
   Des:
        LuaManager 在Lua中对应的管理器
--]]

local LuaManager = 
{
    
}

function LuaManager.RegisterCallBacks()
    local cSharpLuaManager = CS.LuaFramework.LuaManager.Instance
    if cSharpLuaManager == nil then
        return
    end

    -- 注册InitCallBack
    cSharpLuaManager:RegisterInitCallback(function ()
        MissionPassMgr:OnInit() 
    end)
    cSharpLuaManager:RegisterInitCallback(function ()
        MailSystemMgr:OnInit()
    end)
    cSharpLuaManager:RegisterInitCallback(function ()
        ItemSystemMgr:OnInit()
    end)
    cSharpLuaManager:RegisterInitCallback(function ()
        BuffSystemMgr:OnInit()
    end)
    cSharpLuaManager:RegisterInitCallback(function ()
        SystemActivityItemMgr:OnInit()
    end)
    local EntranceProgressMgr = require"GameLogic.ProgressMgr.EntranceProgressMgr"
    cSharpLuaManager:RegisterInitCallback(function ()
        EntranceProgressMgr:OnInit()
    end)
    
    
    
    -- 注册DisPoseCallBack
    cSharpLuaManager:RegisterDisposeCallback(function () 
        MissionPassMgr:OnDispose()
    end)
    cSharpLuaManager:RegisterDisposeCallback(function ()
        MailSystemMgr:OnDispose()
    end)
    cSharpLuaManager:RegisterDisposeCallback(function ()
        ItemSystemMgr:OnDispose()
    end)
    cSharpLuaManager:RegisterDisposeCallback(function ()
        BuffSystemMgr:OnDispose()
    end)
    cSharpLuaManager:RegisterDisposeCallback(function ()
        SystemActivityItemMgr:OnDispose()
    end)
    cSharpLuaManager:RegisterDisposeCallback(function ()
        EntranceProgressMgr:OnDispose()
    end)
end

return LuaManager