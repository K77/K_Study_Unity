--
--------------------------------------------------------------------------------
-- 单例类基类
-- 
-- 用法:
--     local ClassXXX = BaseClass("ClassXXX", Singleton)
--
-- Created by CFD
-- DateTime: 2020.6.13
-- 
--------------------------------------------------------------------------------
--

local Singleton = BaseClass("Singleton")

-- 
function Singleton:GetInstance()
	if rawget(self, "Instance") == nil then
		rawset(self, "Instance", self.New())
	end
	assert(self.Instance ~= nil)
	return self.Instance
end

-- 初始化
function Singleton:__init()
	assert(rawget(self._class_type, "Instance") == nil, self._class_type.__cname.." to create singleton twice!")
	rawset(self._class_type, "Instance", self)
end

-- 析构
function Singleton:__delete()
	rawset(self._class_type, "Instance", nil)
end

function Singleton:Delete()
	self.Instance = nil
end

return Singleton
