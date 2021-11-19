--
--------------------------------------------------------------------------------
-- 协程类
--
-- 描述:Lua中使用Unity协程
-- 用法:
--     1.启动协程：	
--         local obj = gameobject:AddComponent(typeof(CS.XXX.XXX))
--	       co = Coroutine:StartCoroutine(obj, func, ...)
--     2.终止协程：
--         Coroutine:StopCoroutine(obj, co)
-- 注意:
--     1.Lua侧协程都使用Coroutine类
--     2.暂时以Unity的协程为基础，混合使用Lua的一些API，后续实现独立的Lua协程，尤其是性能要求
--     3.需导出Unity侧相关方法配合使用：WaitForSeconds等
--
-- TODO:
--     实现独立的Lua协程
--
-- Created by CFD
-- DateTime: 2020.6.13
-- 
--------------------------------------------------------------------------------
--

local util = require 'Framework.util'

local Coroutine = BaseClass("Coroutine")

-- 启动协程
-- @obj：Unity Monobehavior 对象
-- @func：协程逻辑
-- @...：传递给协程的可变参数
-- 返回：协程
function Coroutine:StartCoroutine(obj, func, ...)
	assert(obj ~= nil and func ~= nil, "StartCoroutine: obj and func 不能为NULL!!!")
	
	-- 生成IEnumerator
	local co = util.cs_generator(func,...)

	-- 启动Unity协程
    return obj:StartCoroutine(co)
end


-- 终止协程
-- @obj：Unity Monobehavior 对象
-- @co：协程
function Coroutine:StopCoroutine(obj, co)
	assert(obj ~= nil and co ~= nil, "StopCoroutine: obj and co 不能为NULL!!!")

	-- 终止Unity协程
	obj:StopCoroutine(co)
end

Coroutine.yield   = coroutine.yield
Coroutine.resume  = coroutine.resume
Coroutine.running = coroutine.running
Coroutine.status  = coroutine.status

return Coroutine