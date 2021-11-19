--
--------------------------------------------------------------------------------
-- 热补丁测试
-- 
--
-- Created by CFD
-- DateTime: 2020.7.2
-- 
--------------------------------------------------------------------------------
--

local HotFixTest = {}

local LuaUpdater = CS.LuaFramework.LuaUpdater

xlua.private_accessible(LuaUpdater)

-- 热补丁方法新逻辑
function HotFixTest:TestHotfixInLua()
	self.tick = self.tick + 1
    if (self.tick % 50) == 0 then
        print('<<<<<<<<Update in lua, tick = ' .. self.tick)
    end
end

-- 注册热补丁
function HotFixTest:Register()

    --xlua.hotfix(LuaUpdater, "Update", self.TestHotfixInLua)

	print("HotFixTest Register...")
end

-- 反注册热补丁
function HotFixTest:UnRegister()

	--xlua.hotfix(LuaUpdater, "Update", nil)

	print("HotFixTest UnRegister...")
end

return HotFixTest