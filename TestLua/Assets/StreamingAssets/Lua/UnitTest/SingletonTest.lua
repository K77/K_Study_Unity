--
--------------------------------------------------------------------------------
-- Singleton类单元测试
-- 
--
-- Created by CFD
-- DateTime: 2020.7.24
-- 
--------------------------------------------------------------------------------
--

local SingletonTest = {}

local Singleton = require "Framework.Common.Singleton"

function SingletonTest:TestSingleton()
    local testSingleton = BaseClass("testSingleton", Singleton)
    assert(testSingleton.Instance == nil, "testSingleton.Instance == nil")
    assert(testSingleton:GetInstance() ~= nil, "testSingleton:GetInstance() == nil")

    testSingleton.val = 100
    assert(testSingleton.val == 100, "testSingleton.val ~= 100")

    testSingleton:GetInstance():Delete()
    assert(testSingleton.Instance == nil, "Singleton::Delete() 删除失败")
end

function SingletonTest:Run()
	self:TestSingleton()
end

return SingletonTest
