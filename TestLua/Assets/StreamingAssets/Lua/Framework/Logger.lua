--
--------------------------------------------------------------------------------
-- 日志类
-- 
-- 描述:
--     上报ES事件等
--
-- Created by CFD
-- DateTime: 2020.6.12
-- 
--------------------------------------------------------------------------------
--

local Logger = BaseClass("Logger")

function Logger.Log(msg)
	Debug.Log(msg)
	--TODO
end

function Logger.LogError(msg)
	Debug.LogError(msg)
	--TODO
end

return Logger