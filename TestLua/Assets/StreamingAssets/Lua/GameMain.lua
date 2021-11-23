--
--------------------------------------------------------------------------------
-- 游戏的Lua入口脚本
-- 
--
-- Created by CFD
-- DateTime: 2020.6.3
-- 
--------------------------------------------------------------------------------
--

--加载全局配置
require "Global.Global"

GameMain = {}

function GameMain:Init()
    -- ToDo
   
end

-- 单元测试
function GameMain:UnitTest()
    if Config.Debug and Config.UnitTest then
        local UnitTest = require "UnitTest.UnitTestMain"
        UnitTest.Run()
    end
end

function GameMain:Test()
    
end

--启动游戏
function GameMain:Start()
    --单元测试
    self:UnitTest()

	--初始化
	self:Init()
 
	--ToDo

    -- 注册Init,Dispose 等CallBack
    LuaManager.RegisterCallBacks()
end


--游戏暂停模块暂停工作
function GameMain:OnApplicationPause()
    -- ToDo
end

--游戏退出模块清理工作
function GameMain:OnApplicationQuit()
    -- ToDo
end
