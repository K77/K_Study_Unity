--
--------------------------------------------------------------------------------
---  热补丁注册/反注册
---
--- Created by CFD.
--- DateTime: 2020.6.3
-- 
--------------------------------------------------------------------------------
--

-- 加载全局工具
require "Framework.LuaUtils"

GameHotFix = {}

-- 加载热修复模块列表
local HotFixModules = require "HotFix.HotFixModules"

-- 注册所有热补丁
function GameHotFix:Start()

    --print("GameHotFix Start...")

    for _,v in ipairs(HotFixModules) do
        local hotfixModule = reimport(v)
        if hotfixModule ~= nil then
           hotfixModule:Register()
        end
    end
end

-- 反注册所有热补丁
function GameHotFix:Stop()

    --print("GameHotFix Stop...")

    for _,v in ipairs(HotFixModules) do
        local hotfixModule = require(v)

        if hotfixModule ~= nil then
           hotfixModule:UnRegister()
        end
    end
end