--
--------------------------------------------------------------------------------
-- Lua全局加载模块
-- 
--
-- Created by CFD
-- DateTime: 2020.6.12
-- 
--------------------------------------------------------------------------------
--

--print("加载 Global/Global.lua")

-- 创建全局配置模块
Config = require "Global.Config"

-- 加载全局工具
require "Framework.LuaUtils"

-- 加载基类，单例类模块
require "Framework.Common.BaseClass"
Singleton = require "Framework.Common.Singleton"

-- 加载活动系统
ActivityMgr = require("GameLogic.Activity.ActivityMgr")
ActivityConfigs = require("GameLogic.Activity.ActivityConfigs")

-- 加载短线任务系统
ShortActMgr = require("GameLogic.ShortActivity.ShortActMgr")

-- 加载日志模块
Logger = require "Framework.Logger"

-- 加载协程
Coroutine = require "Framework.Common.Coroutine"

require("Framework.LuaUpdate")

LuaUtil = require "GameLogic.Util.LuaUtil"

LuaManager = require "Framework.LuaManager"

-- 加载Dialog模块
LuaDlgMgr = require "GameLogic.Dialog.LuaDlgMgr"

-- 加载TriggerMgr模块
TriggerMgr = require "GameLogic.Trigger.TriggerMgr"

-- Unity内置类型
GameObject = CS.UnityEngine.GameObject
Debug = CS.UnityEngine.Debug

--加载json序列化和反序列化模块
json = require("Framework.Json.json")

--加载LuaMesseenger事件系统，仅限于Lua之间传递消息使用,等同于C#内的Messenger
LuaMessenger = require("Framework.LuaMessenger")

LogError = CS.UnityEngine.Debug.LogError

ItemMgr = require "GameLogic.ItemMgr.ItemMgr"

LuaTaskMgr = require "GameLogic.NewTask.LuaTaskMgr"

QuestPlusMgr = require "GameLogic.ActivitySever.QuestPlus.QuestPlusMgr"
NewDailyQuestMgr = require "GameLogic.ActivitySever.NewDailyQuest.NewDailyQuestMgr"

require("GameLogic.ActivitySever.SystemCheckFileVersion")
SystemStateMgr = require "GameLogic.ActivitySever.SystemStateMgr"

LuaTaskDataTransform = require "GameLogic.NewTask.LuaTaskDataTransform"

SocketConnect=require"Framework.Network.SocketConnect"

ABMgr=require "Framework.AssetBundle.LuaABMgr"

IAPMgr=require "Framework.IAP.IAPMgr"

DialogMgr=require "Framework.Dialog.DialogAdapterMgr"

MailSystemMgr = require "GameLogic.MailSystem.MailSystemMgr"
BuffSystemMgr = require "GameLogic.BuffSystem.BuffSystemMgr"
ItemSystemMgr = require "GameLogic.ItemSystem.ItemSystemMgr"
SystemActivityItemMgr = require"GameLogic.ExternalItem.SystemActivityItemMgr"

MissionPassMgr = require "GameLogic.Activity.MissionPass.MissionPassMgr"

